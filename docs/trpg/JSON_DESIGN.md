# TRPG 戦闘状態 JSON設計

2026-12-16：スナップショットおよび戦闘状態一括取得用の構造を合意。

2026-12-21：戦闘状態一括取得APIの契約を確定（[API設計書 5.1](TRPG_API_DESIGN.md#51-api-09-戦闘状態一括取得)）。操作履歴取得APIの詳細設計は未確定。

## 参照先

- [API設計書](TRPG_API_DESIGN.md)
- [DB定義（SQL）](../../DBQuery/)
- [スナップショット例](battle-snapshot.json)
- [戦闘状態一括取得レスポンス例](battle-response.json)

JSONファイルは仕様参照用のサンプルであり、実データや初期投入データではない。両方の例は同じ戦闘状態を示す。

## 1. スナップショット

OPERATION_HISTORY.BEFORE_SNAPSHOT / AFTER_SNAPSHOT に格納するJSONオブジェクト。差分ではなく、その操作前後の復元対象全体をそれぞれ保存する。レスポンス共通項目で包まない。

| JSON項目 | 型 | DB対応・用途 |
|---|---|---|
| round | int | BATTLE.ROUND、1以上 |
| groups | GroupSnapshot[] | 全所属グループのID・STATUS |
| effects | EffectData[] | 有効なキャラクタ効果の全カラム |
| fieldEffects | FieldEffectData[] | 有効なフィールド効果の全カラム |

BATTLE.IDは履歴のBATTLE_IDから特定する。REVISIONは復元対象外であり、Undo・Redo成功時にも1加算する。キャラクタ基本情報、グループ名、所属関係、操作履歴、認証情報は保存しない。効果のIDは復元時に維持する。

## 2. 戦闘状態一括取得

battle-response.jsonは戦闘状態一括取得APIの200 OKレスポンス例。requestId、timeStamp、dataで構成する。GETのURI・リクエスト・ステータスコードおよびrevisionによる取得条件は [API設計書 5.1](TRPG_API_DESIGN.md#51-api-09-戦闘状態一括取得) を参照する。204 No Contentの場合はJSONボディを返さない。

| data内の項目 | 型 | DB対応・用途 |
|---|---|---|
| id | int | BATTLE.ID |
| round | int | BATTLE.ROUND |
| revision | int | BATTLE.REVISION、0以上 |
| groups | GroupData[] | 戦闘に所属する全グループ |
| characters | CharacterData[] | 戦闘に所属する全キャラクタ |
| effects | EffectResponseData[] | 有効なキャラクタ効果 |
| fieldEffects | FieldEffectResponseData[] | 有効なフィールド効果 |

## 3. 要素モデル（スナップショット用クラス名は暫定）

| モデル | プロパティ（C#論理型） |
|---|---|
| GroupSnapshot | id: int、status: byte |
| GroupData | id: int、name: string、status: byte |
| CharacterData | id: int、name: string、groupId: int |
| EffectData | id: int、casterId: int、targetId: int、name: string、remainingTurns: int?、description: string? |
| FieldEffectData | id: int、casterId: int、name: string、centerX: int、centerY: int、radius: int、remainingTurns: int?、description: string? |

取得APIのルートモデルは BattleResponseData、効果の要素モデルは EffectResponseData / FieldEffectResponseData とする。上表の EffectData / FieldEffectData と同じ項目構成であり、Repository内部のBattleStateDto等とは分離する。スナップショットのルートモデル名 BattleSnapshot および要素モデルの具体的なクラス構成は引き続き候補とする。

## 4. 共通ルール

- JSONプロパティはcamelCase。Entityを直接シリアライズしない。
- 配列は空の場合もnullでなく [] とする。すべての掲載プロパティを出力する。nullableな項目は値がない場合も明示的にnullを出力する。
- IDは正の整数。参照先は同一戦闘内に存在すること。
- statusは数値で、0=未行動、1=行動中、2=行動済。行動中のグループは最大1つ。
- remainingTurnsは1～999の整数、またはnull（永続）。0になった効果は物理削除し、現在状態には含めない。
- 効果名は必須、1～100文字、空白のみ不可。descriptionは最大1000文字またはnull。キャラクタ名・グループ名は最大32文字。
- 中心点X/Yは整数（m、負数・0可）、半径は正の整数（m）。
- キャラクタ・グループ・効果は独立配列とし、術者名・対象名などID参照で得られる情報を重複保持しない。
- 効果・フィールド効果の配列には有効なレコードのみを含める。操作履歴や復元用JSONは一括取得レスポンスに含めない。

## 5. 未確定事項

- スナップショットのschemaVersion導入、将来の互換性・移行方法（現サンプルには含めない）。
- スナップショットの配列の順序保証、具体的なC#型・名前空間・シリアライザ設定。取得APIの各配列はID昇順で取得する。
- IDENTITYの復元方法、履歴分岐と無効Redo候補の管理、トランザクションの分離レベルと排他方式。開始・確定・取消の責務は [API設計書 6.6](TRPG_API_DESIGN.md) を参照。
- 操作履歴取得APIの詳細仕様、更新系API等の未確定のHTTPステータスコード・個別エラーコード、その他の未確定事項。

実装や合意により構造が変更された場合は、本書、JSON例、関連API設計書を併せて更新する。
