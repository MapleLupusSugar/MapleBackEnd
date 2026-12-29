# TRPG バフ管理｜機能概要とクラスの責務

[概要・責務](README.md) · [API IF](api.md) · [処理フロー](flows.md) · [テーブル定義](tables.md)

**MapleBackEnd v1.2.0**　設計の基準は [develop の 35848059](https://github.com/MapleLupusSugar/MapleBackEnd/tree/35848059edd74917c3638e215875dec220a04752)。各資料の番号 101～109 は [ConstantValues](../../Constants/ConstantValues.cs) の API ID に対応する。

## 何を管理するか

複数の参加者が同じ戦闘を参照し、グループ単位の手番、ラウンド、キャラクタ効果、円形のフィールド効果を更新する。戦闘ごとに状態と操作履歴を SQL Server に保存する。事前に戦闘・グループ・所属キャラクタが登録されていることを前提とする。

| 利用場面 | API ID | 動作 |
|---|---|---|
| 初期表示・ポーリング | 101 | 戦闘を一括取得。前回と同じ版なら本文を返さない |
| 手番の進行 | 105 → 102 | グループごとに開始・終了し、全員が行動済みになったら次ラウンドへ進む |
| 個別の効果 | 106・107 | 複数対象に一括付与し、対象ごとの効果IDで剥奪する |
| 範囲の効果 | 108・109 | 中心座標と半径を保存し、フィールド効果IDで剥奪する |
| 誤操作の修正 | 103・104 | 戦闘全体を1操作ずつ取り消す、またはやり直す |

履歴の閲覧、戦闘・キャラクタの作成や削除、範囲内キャラクタの自動判定はこの9本の公開APIに含まれない。履歴一覧の取得はRepositoryまで実装済み。

## 状態管理の原則

- **手番**　未行動（0）→ 行動中（1）→ 行動済み（2）。同時に行動中になれるのは戦闘内で1グループ。次ラウンドの開始時に全グループを0へ戻す。
- **残りターン**　術者の所属グループが行動を開始した時点で更新する。対象の手番やラウンド進行では減らない。残り1なら削除、2以上なら1減算、永続なら変更しない。
- **競合**　同じRevisionを見た2人が更新した場合、先に確定した操作だけがその版を消費する。後続のクライアントは409を受けたら最新状態を取得し、操作がまだ必要か判断する。
- **復元**　UNDO・REDOは卓全体で共有する。復元前後で戦闘IDを変えず、Revisionを進める。UNDO後に通常操作が確定すると、その戦闘のREDO対象は削除される。

## クラス間の呼び出し

```mermaid
flowchart TD
    C[Controller] --> S[Service]
    C --> F[ResponseFactory]
    S --> T[TransactionManager]
    S --> R[Repository]
    S --> J[BattleSnapshotSerializer]
    T --> D[AppDbContext]
    R --> D
    D --> DB[(SQL Server)]
```

| 層・実装 | 責務 |
|---|---|
| [Controller](../../Controllers) | ルーティング、入力の受け取り、Serviceの結果をHTTPと共通レスポンスへ変換 |
| [Service](../../Services) | 業務条件の判定、処理の順序、トランザクション範囲、履歴用データの作成。DBアクセスはRepositoryに委譲 |
| [TransactionManager](../../Transactions/TransactionManager.cs) | Serviceが指定した分離レベルで開始し、コミット・ロールバックを実行 |
| [AppDbContext](../../Models/AppDbContext.cs)・[Entities](../../Models/Entities) | 同一リクエスト内のDB操作を共有し、テーブルとエンティティを対応付ける |
| [Requests](../../Models/Requests)・[Responses](../../Models/Responses) | 外部IFの入力制約と応答型を定義。ResponseFactoryがリクエストIDを設定 |
| [Dtos](../../Models/Dtos)・[BattleSnapshotSerializer](../../Utils/BattleSnapshotSerializer.cs) | 層間のデータ受け渡し。BattleStateDto全体と履歴JSONを相互変換 |
| [Handlers](../../Handlers)・[Constants](../../Constants) | 入力不正・未処理例外の共通応答、経路、エラーコード、ログイベント、例外文言を管理 |

### 操作別の担当

| Controller → Service | 主なRepositoryと役割 |
|---|---|
| BattleController → BattleService | BattleRepository がRevision取得・条件付き更新、ラウンド加算。CharacterRepository が全グループを未行動に戻す |
| GroupController → GroupService | CharacterRepository が手番遷移、EffectRepository と FieldEffectRepository が術者単位で残りターンを更新 |
| EffectController → EffectService | EffectRepository が対象別の追加・同名上書き・剥奪 |
| FieldEffectController → FieldEffectService | FieldEffectRepository が範囲効果の生成・剥奪 |

全更新で [BattleStateRepository](../../Repositories/BattleStateRepository.cs) が戦闘の読出しまたは一括復元を、[OperationHistoryRepository](../../Repositories/OperationHistoryRepository.cs) が履歴の登録・選択・取り消し状態の更新を担当する。復元方向を決めるのは BattleService。履歴のJSONをDBへ反映する際の削除・再登録順は [処理フロー](flows.md) を参照。

## 読み方

画面との接続は [API IF](api.md) の例から、処理の変更は [処理フロー](flows.md) の該当IDから確認する。データ項目を追加するときは [テーブル定義](tables.md)、Entity、取得・復元のマッピング、DTO、応答型を照合する。履歴JSONにはDTOの必須プロパティが含まれるため、変更時は既存履歴を復元できるか確認する。
