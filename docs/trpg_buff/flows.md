# TRPG バフ管理｜API別処理フロー

[概要・責務](README.md) · [API IF](api.md) · [処理フロー](flows.md) · [テーブル定義](tables.md)

番号は [API IF設計書](api.md) と共通。入力検証で失敗した場合はServiceを呼ばず400を返す。以下のHTTPステータスはControllerによる変換後の値を示す。

## 更新8本の共通処理

```mermaid
flowchart TD
    A[ReadCommitted で開始] --> B{戦闘IDとRevisionが一致}
    B -->|いいえ| C[ロールバックして409]
    B -->|はい| D[Revisionを1加算]
    D --> E{操作の種類}
    E -->|通常| F[操作前の状態を取得]
    F --> G[業務条件を判定して更新]
    G --> H[操作後の状態を取得]
    H --> I[REDO対象を破棄して履歴を追加]
    E -->|UNDO・REDO| J[履歴を選択して状態を復元]
    J --> K[履歴の取り消し状態を更新]
    I --> L[コミットして200]
    K --> L
```

1. [BattleRepository.IncrementRevision](../../Repositories/BattleRepository.cs) が戦闘IDと要求Revisionを条件に、1回のUPDATEで一致判定と加算を行う。更新件数が1件でなければ処理を打ち切る。
2. 通常操作（102、105～109）は加算後に操作前の状態を取得する。したがって前後のJSON内のRevisionは同じ値になる。新旧の判定には現在のBATTLE.REVISIONを使う。
3. 業務条件を満たさなければ、各節に示した400または409を返す前にロールバックする。Revisionの加算も取り消される。
4. 通常操作が成功したら、操作後の状態を取得し、前後を [BattleSnapshotSerializer](../../Utils/BattleSnapshotSerializer.cs) でJSON化する。CreateHistoryが同一戦闘のIS_UNDONE=1を全削除し、操作概要・前後のJSON・UTC日時・IS_UNDONE=0を1件登録する。
5. Serviceがコミットして成功を返す。処理中の例外はロールバックして再送出する。ロールバックには要求のキャンセルに影響されない CancellationToken.None を使う。

## 101｜戦闘取得

[BattleService.GetBattleData](../../Services/BattleService.cs) は更新共通処理を通らない。SQL ServerのSNAPSHOT分離を利用できることが前提。

1. Snapshotで開始し、戦闘IDから現在のRevisionだけを取得する。
2. 要求Revisionが指定され、現在値と一致したらコミットして204。戦闘が存在しなければコミットして404。
3. それ以外はGetBattleStateで戦闘、グループ、所属キャラクタ、効果を取得する。キャラクタ効果は対象、フィールド効果は術者の所属で絞る。
4. BattleResponseDataへ変換してコミットし、200で返す。読み取りで履歴やRevisionは変化しない。

## 102｜ラウンド進行

[BattleService.AddRound](../../Services/BattleService.cs)

1. 操作前のグループに行動済み以外が1件でもあれば400（RoundNotCompleted）。
2. IncrementRoundでROUNDを1加算し、InitStatusで同一戦闘の全グループを未行動に戻す。残りターン数は変えない。
3. 進行前後のラウンド数を概要に含め、通常操作として履歴を確定する。

## 103・104｜取り消し・やり直し

[BattleService.Undo / Redo](../../Services/BattleService.cs) と [OperationHistoryRepository](../../Repositories/OperationHistoryRepository.cs)。いずれもRevision更新後、同一戦闘内で次の条件に合う1件を探す。

| ID | 取得メソッド | 条件 | 採用するID | 復元元 | 復元後 |
|---|---|---|---|---|---|
| 103 | GetHistoryUndo | IS_UNDONE=0 | 最大 | BEFORE_SNAPSHOT | IS_UNDONE=1 |
| 104 | GetHistoryRedo | IS_UNDONE=1 | 最小 | AFTER_SNAPSHOT | IS_UNDONE=0 |

1. 履歴がなければロールバックし、InvalidOperationを返す。Controllerは103ならUNDO_HISTORY_NOT_FOUND、104ならREDO_HISTORY_NOT_FOUNDとして400を返す。
2. 履歴IDを保持し、選択したJSONをBattleStateDtoにデシリアライズする。読み取れないJSON、nullの状態、配列内のnull要素などは例外として扱う。
3. [RestoreFromSnapShot](../../Repositories/BattleStateRepository.cs) が戦闘IDの一致を確認し、BATTLEのROUNDのみ復元する。更新が1件でなければ失敗する。
4. 現在の所属関係から対象を絞り、EFFECT → FIELD_EFFECT → CHARACTER → CHARACTER_GROUPの順に削除する。BATTLEとOPERATION_HISTORYは保持する。
5. スナップショットのIDを明示し、グループ、キャラクタ、両種の効果の順に保存する。復元対象は当該戦闘のみ。過去のRevisionは書き戻さない。
6. UpdateIsUndoneで取得した履歴IDのフラグを更新し、1件更新できたらコミットする。0件なら例外となり復元も取り消す。UNDO・REDO自体は新規履歴を作らない。

**分岐例**　A→B→Cの順に通常操作した後、2回UNDOするとBとCが取り消し済みになる。ここでREDOするとBを再適用する。代わりに新規操作Dを確定するとB・Cを削除し、履歴はA→Dになる。Dが失敗すればB・Cは残る。

## 105｜手番開始・終了

[GroupService.TransitStatus](../../Services/GroupService.cs)

1. 操作前のグループ一覧に指定IDがなければ409。状態が未行動なら開始、行動中なら終了として扱う。
2. 開始時に行動中のグループがあれば400。CharacterRepository.TransitStatusで0→1または1→2へ遷移させる。既に行動済みなど、遷移できなければ400。
3. 開始時だけ両効果のSubtractRemainingByGroupを実行する。術者がそのグループに属する効果のうち、残り1を先に物理削除し、残り2以上を1減らす。nullはそのまま保持する。
4. 手番遷移と効果の変化をまとめて1件の履歴にする。UNDOで両方が戻る。

## 106｜キャラクタ効果の付与・上書き

[EffectService.AddEffect](../../Services/EffectService.cs)

1. 操作前のキャラクタID集合に術者と全対象が含まれるか確認する。1人でも欠ければ全体を409で拒否する。
2. EffectRepositoryが対象ID群と効果名で既存行を一括取得する。対象ごとに未登録なら追加し、同名ならIDと効果名を維持して術者・残りターン・説明を置き換える。
3. 全対象をまとめて保存し、効果名・術者名・対象名を含む履歴を1件作る。

## 107｜キャラクタ効果の剥奪

[EffectService.DeleteEffect](../../Services/EffectService.cs)

1. 操作前のEffectsからeffectIdで1件を探す。存在しなければ409。
2. 該当IDの効果のみ削除する。削除できなければ409。他の対象の同名効果には影響しない。
3. 削除前の情報から概要を作り、操作後の状態とともに履歴を確定する。

## 108｜フィールド効果の生成

[FieldEffectService.AddFieldEffect](../../Services/FieldEffectService.cs)

1. 術者が戦闘内に存在しなければ409。
2. 術者、名称、中心座標、半径、残りターン、説明から新規行を作る。同名・同一座標でも上書きしない。1件登録できなければ例外とする。
3. SaveHistoryAndCommitで操作後の状態を取得し、名称・術者名・中心座標・半径を含む履歴を登録してコミットする。

## 109｜フィールド効果の剥奪

[FieldEffectService.DeleteFieldEffect](../../Services/FieldEffectService.cs)

1. 操作前のFieldEffectsでfieldEffectIdを照合する。戦闘内に存在しなければ409。
2. 指定IDの行だけを削除する。削除できなければ409。
3. 削除した効果の名前とIDから概要を作り、SaveHistoryAndCommitで履歴と削除を確定する。
