# TRPG Buff Manager API設計書 v0.1

## 1. 目的・対象範囲

TRPG戦闘管理機能のユーザ向けAPIについて、HTTPメソッド、URI、リクエスト、処理仕様およびレスポンスの基本方針を定義する。

- 対象は必須の更新系8エンドポイントと戦闘状態一括取得API（API-09）。
- 操作履歴取得API（API-10）は未定義。
- キャラクタ効果・フィールド効果の直接編集は努力目標とし、詳細設計は未実施。
- 管理用API（一括初期化、キャラクタ・グループ設定等）は本書の対象外。
- **更新系APIの正常レスポンスは3.2、戦闘状態一括取得APIのHTTPステータスコードとエラーコードは5.1に定義する。** 更新系API等の異常時ステータスコード・個別エラーコード・メッセージの候補は引き続き設計案とする。

参照資料：

- [TRPG要件定義書 v0.2（参照コミット）](https://github.com/MapleLupusSugar/MapleWebSite/blob/0aa849ccf2b4cab612ccbb809fc8a19b7b8de5fc/TRPG_REQUIREMENTS_v0.2.md)
- [既存システム構成](../architecture/ARCHITECTURE.md)

WebAppがユーザ向けの画面・通信窓口を担い、BackEndが戦闘ルール、状態検証、更新および永続化を担当する。本書では合意済みの論理APIパスをBackEndの設計にも使用する案とする。WebAppの中継ルートおよび外部公開構成は別途決定し、BackEndの直接外部公開を前提としない。

## 2. API一覧

| ID | Method | URI | 概要 | 優先度 |
|---|---|---|---|---|
| API-01 | PATCH | `/api/trpg/battles/{battleId}/groups/{groupId}/status` | 手番開始・終了 | 必須 |
| API-02 | PUT | `/api/trpg/battles/{battleId}/effects` | キャラクタ効果付与・上書き | 必須 |
| API-03 | DELETE | `/api/trpg/battles/{battleId}/effects/{effectId}` | キャラクタ効果剥奪 | 必須 |
| API-04 | POST | `/api/trpg/battles/{battleId}/field-effects` | フィールド効果付与 | 必須 |
| API-05 | DELETE | `/api/trpg/battles/{battleId}/field-effects/{fieldEffectId}` | フィールド効果剥奪 | 必須 |
| API-06 | PATCH | `/api/trpg/battles/{battleId}/round` | ラウンド更新 | 必須 |
| API-07 | POST | `/api/trpg/battles/{battleId}/undo` | Undo | 必須 |
| API-08 | POST | `/api/trpg/battles/{battleId}/redo` | Redo | 必須 |
| API-09 | GET | `/api/trpg/battles/{battleId}` | 戦闘状態一括取得 | 必須 |
| API-10 | GET | 未定義 | 操作履歴取得 | 必須 |
| API-11 | PATCH（候補） | 未定義 | キャラクタ効果直接編集 | 努力目標 |
| API-12 | PATCH（候補） | 未定義 | フィールド効果直接編集 | 努力目標 |

## 3. 共通仕様

### 3.1 リクエスト

単一リソースの識別子はルートパラメータに配置し、検索・絞り込み等の条件はクエリパラメータに配置する。更新内容や複数対象の指定はJSONボディに含める。Controllerはルートの各IDとBodyまたはQueryのリクエストクラスを別々に受け取り、入力検証後にServiceへ渡す。

JSONプロパティ名はcamelCaseとする。型はC#の論理型で記載する。

| 項目 | 型 | 制約 |
|---|---|---|
| battleId（Path） | int | API-01～09で必須。対象戦闘の正の整数ID |
| groupId・effectId・fieldEffectId（Path） | int | 個別の操作対象を指定する場合に必須。指定戦闘に属する正の整数ID |
| revision | int | 全更新系APIで必須、0以上。クライアントが最後に取得した戦闘状態のREVISION |

更新系APIのrevisionは必須であり、省略を0とみなしてはならない。戦闘状態一括取得のrevisionは任意とする（5.1参照）。PUT・POST・PATCHはJSONボディに含め、DELETEはクエリパラメータ（例：`?revision=10`）に含める。DELETEは本文を使用しない。ETag/If-Matchによる条件付きリクエストへの変更は今回の対象外とする。

nullableなremainingTurnsは必須プロパティとし、明示的なnull（永続）と省略（入力不正）を区別する。descriptionは省略およびnullを許容する。

### 3.2 正常レスポンス

更新系API（API-01～API-08）は正常時にHTTP 200 OKを返す。レスポンスボディは共通項目requestIdとtimeStampのみとし、API固有のdataは含めない。生成ID、更新後のREVISION、戦闘状態も返さない。必要な情報はGET APIで取得する。

Controllerは `ResponseFactory.CreateSuccess()` が生成する非ジェネリックな `SuccessResponse` を使用し、`Ok(...)` で返却する。データを返すAPIは従来どおり `CreateSuccess<T>(T data)` を使用する。

```json
{
  "requestId": "example-request-01",
  "timeStamp": "2026-12-21T12:00:00Z"
}
```

### 3.3 異常レスポンス

既存のErrorResponseを利用する。ARCHITECTURE.mdに記載された共通項目を維持し、errorCodeおよびerrorMessageを必須とする。例外の内部詳細やスナップショットを公開しない。

以下は形式を示す例であり、更新系API等の異常時ステータスコード、エラーコード、文言は未確定。戦闘状態一括取得については5.1を参照する。

```json
{
  "requestId": "example-request-01",
  "timeStamp": "2026-12-16T12:00:00+00:00",
  "errorCode": "REVISION_CONFLICT",
  "errorMessage": "戦闘状態が更新されています。"
}
```

| 異常時HTTP候補（未確定） | 条件 | エラーコード候補（未確定） |
|---|---|---|
| 400 | 必須項目の欠落、型・範囲・文字数不正 | INVALID_REQUEST |
| 400 | 対象ID重複、異なる戦闘のキャラクタ指定 | INVALID_TARGETS |
| 404 | 指定の戦闘、グループ、キャラクタ、効果が存在しない | RESOURCE_NOT_FOUND |
| 409 | revision不一致（本文・クエリによる競合検知の場合） | REVISION_CONFLICT |
| 412 | If-Matchによる事前条件不成立（採用する場合） | REVISION_CONFLICT |
| 409 | 不正な状態遷移、別グループの行動中 | INVALID_ACTION_STATE |
| 409 | Undo・Redo可能な操作なし | UNDO_NOT_AVAILABLE / REDO_NOT_AVAILABLE |
| 500 | 未処理例外、DB異常等 | SERVER_ERROR |

既存のモデル検証、ResponseFactory、Errors/ErrorDefinition、GlobalExceptionHandlerに従う。認証・認可の具体的なステータスコードはアクセス制御設計と合わせて決定する。

### 3.4 更新の整合性

以下は確定した業務要件を満たすための共通処理方針。具体的なロック方式、トランザクション分離レベル、EF Core実装は内部設計で決定する。

1. 入力形式を検証する。
2. ルートのbattleIdで戦闘を特定する。
3. 戦闘単位で更新を直列化し、同一トランザクション内でrevisionと現在のREVISIONの一致、操作対象の所属と業務条件を検証する。
4. 通常操作では操作前スナップショットを取得し、業務処理を実行し、操作後スナップショットおよび操作履歴を保存する。
5. Undo・Redoでは該当スナップショットを復元し、履歴の状態を更新する。通常操作としてUndoスタックに積み直さない。
6. 正常な更新操作1回につきREVISIONを1加算し、戦闘状態・履歴・REVISIONを一括コミットする。
7. 失敗時は更新全体をロールバックする。失敗した操作でREVISIONを増加させない。

REVISIONはスナップショットによる復元対象外。同一revisionの更新が同時に要求された場合、最大1件のみ成功することを保証する。通信再試行で古いrevisionの要求を無条件に再適用しない。

## 4. 更新系API詳細

### 4.1 API-01 手番開始・終了

```http
PATCH /api/trpg/battles/1/groups/3/status
Content-Type: application/json
```

| パラメータ | 位置 | 型 | 必須 | 内容 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID |
| groupId | Path | int | ○ | CHARACTER_GROUP.ID |
| revision | Body | int | ○ | 共通仕様 |

```json
{
  "revision": 10
}
```

status等の固有パラメータは不要。サーバ側で現在の状態から次状態を決定する。

| 現在のSTATUS | 処理 | 次のSTATUS |
|---|---|---|
| 0：未行動 | 他グループが行動中でなければ開始 | 1：行動中 |
| 1：行動中 | 行動終了 | 2：行動済 |
| 2：行動済 | 拒否 | 変更なし |

行動開始時は所属する全キャラクタが術者となっているキャラクタ効果・フィールド効果のうち、非永続のものをそれぞれ1回減算する。残り1ターンの効果は削除し、永続効果は変更しない。状態変更と全効果の更新を一つの操作として保存する。行動終了時は効果の減算を行わない。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：グループ不存在、revision不一致、他グループ行動中、行動済からの遷移要求。

### 4.2 API-02 キャラクタ効果付与・上書き

```http
PUT /api/trpg/battles/1/effects
Content-Type: application/json
```

パスの `battleId` は必須（BATTLE.ID）。以下はリクエストボディの項目。

| パラメータ | 型 | 必須 | 内容・制約 |
|---|---|---|---|
| casterId | int | ○ | 術者のCHARACTER.ID、正の整数 |
| targetIds | int[] | ○ | 対象のCHARACTER.ID、1件以上、重複不可、各IDは正の整数 |
| name | string | ○ | 効果名、1～100文字、空白のみ不可 |
| description | string? | × | 効果説明、最大1000文字 |
| remainingTurns | int? | ○ | 1～999、nullは永続 |
| revision | int | ○ | 共通仕様 |

```json
{
  "casterId": 1,
  "targetIds": [2, 3, 4],
  "name": "攻撃力上昇",
  "description": "攻撃力+2",
  "remainingTurns": 3,
  "revision": 10
}
```

術者・全対象の存在とbattleIdで指定した戦闘への所属を検証する。自己付与を許可する。対象ごとにEFFECTレコードを独立して作成し、同一対象・同名効果が存在すれば術者・継続ターン数・説明を含めて上書きする。既存レコードのIDは維持する方針。複数対象への付与は一回の操作とし、一件でも失敗した場合は全件をロールバックする。名前の比較はDBのUNIQUE制約と矛盾しないこと。説明の省略時はnullとして置換する案とし、比較・正規化の詳細は内部設計で確認する。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：入力不正、キャラクタ不存在、対象重複、戦闘不一致、revision不一致。

### 4.3 API-03 キャラクタ効果剥奪

```http
DELETE /api/trpg/battles/1/effects/10?revision=11
```

| パラメータ | 位置 | 型 | 必須 | 内容 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID |
| effectId | Path | int | ○ | EFFECT.ID |
| revision | Query | int | ○ | 共通仕様 |

固有パラメータなし。指定した1件の効果を物理削除する。複数対象に付与された他の効果は変更しない。削除された効果はスナップショットから復元できる。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：効果不存在、revision不一致。

### 4.4 API-04 フィールド効果付与

```http
POST /api/trpg/battles/1/field-effects
Content-Type: application/json
```

パスの `battleId` は必須（BATTLE.ID）。以下はリクエストボディの項目。

| パラメータ | 型 | 必須 | 内容・制約 |
|---|---|---|---|
| casterId | int | ○ | 術者のCHARACTER.ID、正の整数 |
| name | string | ○ | 効果名、1～100文字、空白のみ不可 |
| centerX | int | ○ | 中心点X座標（m）、負数・0を許容 |
| centerY | int | ○ | 中心点Y座標（m）、負数・0を許容 |
| radius | int | ○ | 半径（m）、1以上 |
| remainingTurns | int? | ○ | 1～999、nullは永続 |
| description | string? | × | 効果説明、最大1000文字 |
| revision | int | ○ | 共通仕様 |

```json
{
  "casterId": 1,
  "name": "火炎領域",
  "centerX": 10,
  "centerY": 0,
  "radius": 5,
  "remainingTurns": 3,
  "description": "範囲内に継続ダメージ",
  "revision": 10
}
```

術者の存在とbattleIdで指定した戦闘への所属を検証し、FIELD_EFFECTに新規レコードを作成する。同名・同一範囲の登録を含め、既存効果との重複を許可する。座標と半径は整数とし、次元数の管理やキャラクタの範囲内判定は行わない。1次元利用時は利用者側がcenterY=0を指定する。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：入力不正、術者不存在、revision不一致。

### 4.5 API-05 フィールド効果剥奪

```http
DELETE /api/trpg/battles/1/field-effects/5?revision=11
```

| パラメータ | 位置 | 型 | 必須 | 内容 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID |
| fieldEffectId | Path | int | ○ | FIELD_EFFECT.ID |
| revision | Query | int | ○ | 共通仕様 |

固有パラメータなし。指定した1件のフィールド効果を物理削除する。同名・重複範囲の他の効果には影響しない。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：効果不存在、revision不一致。

### 4.6 API-06 ラウンド更新

```http
PATCH /api/trpg/battles/1/round
Content-Type: application/json
```

| パラメータ | 位置 | 型 | 必須 | 内容 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID |
| revision | Body | int | ○ | 共通仕様 |

```json
{
  "revision": 10
}
```

行動中のグループが存在する場合は拒否する。未行動グループが残っていても許可する。ROUNDを1加算し、所属する全グループのSTATUSを0（未行動）に戻す。効果の継続ターン数は変更しない。一回のUndoで全変更を復元可能とする。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：戦闘不存在、行動中グループあり、revision不一致。

### 4.7 API-07 Undo

```http
POST /api/trpg/battles/1/undo
Content-Type: application/json
```

| パラメータ | 位置 | 型 | 必須 | 内容 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID |
| revision | Body | int | ○ | 共通仕様 |

```json
{
  "revision": 10
}
```

現在の履歴系列における最新の未取り消し通常操作をサーバ側で特定し、BEFORE_SNAPSHOTから復元する。対象履歴を取り消し済みとし、連続Undoを許可する。操作者による制限は設けない。履歴IDの指定は不要。操作履歴やREVISION自体は復元しない。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：戦闘不存在、Undo対象なし、revision不一致、復元失敗。

### 4.8 API-08 Redo

```http
POST /api/trpg/battles/1/redo
Content-Type: application/json
```

| パラメータ | 位置 | 型 | 必須 | 内容 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID |
| revision | Body | int | ○ | 共通仕様 |

```json
{
  "revision": 10
}
```

直前に取り消した再適用可能な通常操作をサーバ側で特定し、AFTER_SNAPSHOTから復元する。対象履歴を未取り消し状態に戻す。複数回Undoした場合は逆順にRedoする。Undo後に新規通常操作が成功した場合、以前のRedo候補は再適用できないものとする。

正常時は200 OK（共通項目のみ。3.2参照）。異常条件：戦闘不存在、Redo対象なし、revision不一致、復元失敗。

## 5. GET API

### 5.1 API-09 戦闘状態一括取得

指定した戦闘の現在状態を取得する。数秒ごとのポーリング、初回表示、更新操作成功後および通信復帰後の状態同期に使用する。

```http
GET /api/trpg/battles/1?revision=15
```

初回取得などクライアントが状態を保持していない場合は `GET /api/trpg/battles/1` とする。リクエストボディは使用しない。

| パラメータ | 位置 | 型 | 必須 | 内容・制約 |
|---|---|---|---|---|
| battleId | Path | int | ○ | BATTLE.ID、正の整数 |
| revision | Query | int? | × | クライアントが保持する戦闘状態のREVISION、0以上。省略時はnull |

#### レスポンス

| HTTPステータス | 条件 | レスポンスボディ・エラーコード |
|---|---|---|
| 200 OK | 戦闘が存在し、revisionが省略されたかDBのREVISIONと不一致 | `SuccessResponse<BattleResponseData>`（全戦闘状態） |
| 204 No Content | 戦闘が存在し、revisionがDBのREVISIONと一致 | 本文なし（共通レスポンス形式で包まない） |
| 400 Bad Request | battleId・revisionの型または範囲が不正 | ErrorResponse / INVALID_REQUEST |
| 404 Not Found | 指定された戦闘が存在しない | ErrorResponse / RESOURCE_NOT_FOUND |
| 500 Internal Server Error | 未処理例外、DB異常、サービスの戻り値不正等 | ErrorResponse / SERVER_ERROR |

revisionの大小に関係なく、不一致なら差分ではなく全データを返す。204の場合はクライアントの保持状態を変更しない。404のメッセージは「指定された戦闘が見つかりません。」とする。

200のレスポンスは共通項目requestId、timeStampとdataを持ち、dataに戦闘ID、現在ラウンド、REVISION、グループ、キャラクタ、キャラクタ効果、フィールド効果を含める。操作履歴および復元用JSONは含めない。詳細は [JSON設計](JSON_DESIGN.md) および [レスポンス例](battle-response.json) を参照する。

ポーリング時の古い応答の再利用を避けるため、キャッシュを禁止する（`Cache-Control: no-store`）。ETagやIf-None-Matchによる条件付き取得は使用しない。

#### 内部処理

1. Controllerで入力検証後、BattleServiceを呼び出す。
2. ServiceがSNAPSHOT分離レベルでトランザクションを開始する。
3. revisionの指定有無にかかわらずBattleRepositoryで現在のREVISIONを取得する。
4. 戦闘が存在しなければNotFound、revisionが指定されていて一致すればUnchangedとし、いずれの場合もCommitしてトランザクションを終了する。全戦闘状態は取得しない。
5. revision省略または不一致の場合、同一トランザクション内でBattleStateRepositoryが戦闘全体を取得し、BattleStateDtoを返す。
6. ServiceがBattleResponseDataへ変換し、Commit後にSuccessとデータを返す。例外発生時はログ記録後にRollbackを試行し、例外を再送出する。
7. ControllerがServiceの結果種別に従い200・204・404を返す。200・404ではResponseFactoryを使用し、想定外の結果は例外とする。

REVISION取得から全戦闘状態取得まで同一のSNAPSHOTトランザクションを使用することで、別の更新処理と並行しても一貫した状態を返す。SQL Serverの対象DBでは `ALLOW_SNAPSHOT_ISOLATION ON` が必要となる。GETではREVISIONを変更しない。

### 5.2 API-10 操作履歴取得（未定義）

戦闘状態一括取得とは別APIとする。操作履歴の閲覧に復元用JSONスナップショットを返す必要はない。URI、リクエスト、レスポンス構造、ステータスコードは今後決定する。

## 6. 内部設計への引継ぎ

### 6.1 データ管理

スナップショットのJSON構造は [JSON設計](JSON_DESIGN.md) および [スナップショット例](battle-snapshot.json) を参照。

対象テーブルは dbo.BATTLE、dbo.CHARACTER_GROUP、dbo.CHARACTER、dbo.EFFECT、dbo.FIELD_EFFECT、dbo.OPERATION_HISTORY。

スナップショットにはラウンド数、グループ行動状態、有効なキャラクタ効果・フィールド効果の復元に必要な全項目（IDを含む）を保存する。キャラクタ・グループ基本情報および所属関係、REVISION、認証情報、履歴自身は復元対象外。

操作履歴はOPERATION_DESCRIPTIONにBackEndで生成した文面を保存し、操作種別Enumは設けない。BEFORE_SNAPSHOT・AFTER_SNAPSHOTはJSON形式とする。

### 6.2 履歴管理の未決事項

IS_UNDONEだけでは、Undo後に新規操作した場合の無効になったRedo候補と再適用可能な候補を常に識別できない。操作履歴を保持する要件もあるため、旧Redo候補の単純削除を確定仕様としない。履歴系列の管理方法、必要な追加情報またはDB定義変更、Undo・Redoそのものの閲覧履歴への記録方法を内部設計で決定する。

また、IDENTITY主キーの復元方法、復元時の制約違反回避、戦闘単位の操作順序、ROUND・REVISIONの整数上限に達した場合の挙動も内部設計で決定する。

### 6.3 既存実装規則への準拠

ARCHITECTURE.mdに従いController・Service・Repositoryの責務を分離する。APIパス・エラー定義・ログ定義は既存の定数管理方針に従う。Controller/Service/Repositoryの開始・内部経過・分岐・終了をDebug、HTTP開始・終了をInformation、続行可能な異常をWarning、明示的な例外送出・再送出の直前と共通例外ハンドラでの未処理例外の記録をErrorとする。Repositoryの再設計方針は6.4を参照。スナップショットや説明文全文を無条件にログ出力しない。

### 6.4 リソース単位のRepository構成

テーブルとRepositoryの一対一対応を廃止し、操作対象のリソース単位で分割する。必要な取得・更新条件に応じて複数テーブルの参照やJOINを許容する。

| Repository | 責務 | 主な対象テーブル |
|---|---|---|
| CharacterRepository | キャラクタ情報取得、行動状態遷移・初期化 | CHARACTER、CHARACTER_GROUP |
| EffectRepository | キャラクタ効果取得・付与・剥奪・ターン数更新 | EFFECT、CHARACTER |
| BattleRepository | 戦闘情報取得、ラウンド進行・REVISION管理 | BATTLE |
| FieldEffectRepository | フィールド効果取得・生成・削除・ターン数更新 | FIELD_EFFECT、CHARACTER |
| BattleStateRepository | 戦闘状態一括取得、履歴用スナップショット取得・復元 | OPERATION_HISTORYを除く5テーブル |
| OperationHistoryRepository | 操作履歴取得・登録・更新 | OPERATION_HISTORY |

ラウンド進行ではBattleRepositoryがROUNDを操作し、CharacterRepositoryが行動状態を初期化する。Serviceが同一トランザクション内で両操作を制御する。

Undo・RedoではServiceが復元する履歴・スナップショットを決定し、BattleStateRepositoryが指定された状態を復元する。OperationHistoryRepositoryは履歴を管理し、BattleRepositoryはREVISIONを加算する。REVISIONとキャラクタ・グループ基本情報は復元対象外。

### 6.5 再設計の進捗

旧インターフェース・実装は取り下げ、新構成の6種類について空のインターフェースと実装クラスを用意する。CharacterGroupRepositoryはCharacterRepositoryへ統合する方針とし、旧ファイルを廃止する。各メソッドの定義、実装、DI登録の追加、旧ログ・例外定数の整理は今後の設計・製造で行う。

### 6.6 トランザクションの実行範囲

Service は [ITransactionManager](../../Transactions/Interfaces/ITransactionManager.cs) と各 Repository を同一 DI スコープで受け取る。管理クラスの状態と例外は [システム構成](../architecture/ARCHITECTURE.md) を参照。以下は Service 実装時の呼び出し方針。

1. `Begin(isolationLevel, cancelToken)` が成功した後に、その操作の取消責任を引き受ける。二重開始に失敗した側が先行処理を取り消さないようにする。
2. 同じスコープで必要な検証・スナップショット取得・各 Repository の更新・履歴処理を順に実行する。業務上の早期終了で更新を破棄するときも `Rollback` を呼ぶ。
3. 全処理の成功後に `Commit(cancelToken)` を呼ぶ。更新中の例外や DB の確定失敗時には `Rollback` を試行する。リクエスト中断時は取消用に有効なトークンを渡す。取消自体が失敗した場合も元の例外を保持する。
4. 通信断などで確定結果が不明な場合は、取消成功を前提に再実行しない。DB の確定成功後に破棄だけが失敗した場合、管理クラスには取消対象が残らない。

トランザクションの開始・確定・取消は管理クラスが担当する。戦闘状態一括取得はSNAPSHOT分離レベルを使用する（5.1参照）。更新の直列化方式、分離レベル、戦闘単位のロック方式は別途決定する。

## 7. 確認項目（テスト設計への引継ぎ案）

| 対象 | 主な確認事項 |
|---|---|
| 更新系正常レスポンス | 200 OK、requestId・timeStampのみ、dataなし |
| 共通 | 対象IDのルート欠落（ルート不一致）、型不正・範囲外、更新系APIのrevision欠落・不一致・同時更新、更新失敗時に状態・履歴・REVISIONが変わらない |
| 手番 | 未行動→行動中→行動済、異なるグループの同時行動拒否、所属全術者の減算、永続効果の保持、失効削除 |
| キャラクタ効果 | 複数付与、同名上書き、自己付与、対象重複・戦闘不一致の拒否、個別剥奪 |
| フィールド効果 | 同名重複、整数座標、半径0以下・小数の拒否、個別剥奪 |
| ラウンド | 未行動が残っていても更新可能、行動中は拒否、効果ターン数不変 |
| Undo・Redo | 連続復元、複数変更の一括復元、REVISION増加、再起動後の復元、新規操作後のRedo拒否 |
| 戦闘状態取得 | revision省略・一致・不一致（大小両方）、戦闘不存在、入力不正、空配列、並行更新時の状態の一貫性、204の本文なし、キャッシュ禁止 |

更新系APIの正常レスポンスは3.2、戦闘状態一括取得APIの仕様は5.1に定義した。操作履歴取得API、更新系API等の未確定の異常時HTTPステータスコード・エラーコード、その他のBackEnd内部設計および努力目標・管理用APIは引き続き未確定である。
