# TRPG バフ管理｜APIインターフェース設計書

[概要・責務](README.md) · [API IF](api.md) · [処理フロー](flows.md) · [テーブル定義](tables.md)

## 1. 共通仕様

基点は `/api/trpg/battles/{battleId}`。下表では基点に続くパスを記載する。パス上のIDはすべて1以上の32ビット符号付き整数。本文を送る場合は `Content-Type: application/json` を使用する。

| ID | 操作 | メソッド | 追加パス | 入力 | 成功 | 固有の失敗 |
|---|---|---|---|---|---|---|
| 101 | 戦闘取得 | GET | なし | Query・revision 任意 | 200 / 204 | 404 戦闘なし |
| 102 | ラウンド進行 | PATCH | /round | Body A | 200 | 400 未行動・行動中あり |
| 103 | 取り消し | POST | /undo | Body A | 200 | 400 取り消し対象なし |
| 104 | やり直し | POST | /redo | Body A | 200 | 400 やり直し対象なし |
| 105 | 手番開始・終了 | PATCH | /groups/{groupId}/status | Body A | 200 | 400 遷移不可、409 グループなし |
| 106 | キャラクタ効果付与・上書き | PUT | /effects | Body B | 200 | 409 術者・対象が戦闘外 |
| 107 | キャラクタ効果剥奪 | DELETE | /effects/{effectId} | Query・revision 必須 | 200 | 409 対象効果なし |
| 108 | フィールド効果生成 | POST | /field-effects | Body C | 200 | 409 術者が戦闘外 |
| 109 | フィールド効果剥奪 | DELETE | /field-effects/{fieldEffectId} | Query・revision 必須 | 200 | 409 対象効果なし |

全APIで入力不正は400。更新8本は戦闘IDとRevisionによる条件付き更新が0件なら409。戦闘IDが存在しない場合も更新では409になる。エラーの判定にはHTTPステータスと `errorCode` を使う。

## 2. リクエスト

### Query｜101・107・109

`revision` は0以上の整数。初回GETは省略し、以後は直近のGETで受け取った値を送る。DELETEは本文を送らず、削除対象のIDをパスに置く。各例は独立したリクエストを示す。

```http
GET /api/trpg/battles/1
GET /api/trpg/battles/1?revision=7
DELETE /api/trpg/battles/1/effects/41?revision=7
DELETE /api/trpg/battles/1/field-effects/51?revision=7
```

### Body A｜102・103・104・105

```json
{"revision":7}
```

105の開始・終了はサーバーが現在の状態から決定する。103・104は操作履歴IDの指定を受け付ける仕様ではなく、戦闘ごとに復元対象を選ぶ。

### Body B｜106

```json
{
  "revision": 7,
  "casterId": 11,
  "targetIds": [11, 12],
  "name": "防護",
  "remainingTurns": 2,
  "description": "防御力+2"
}
```

同じ対象に同名の効果があれば、効果IDと名前を維持して術者・残りターン・説明を上書きする。説明を省略すると既存の説明もnullになる。

### Body C｜108

```json
{
  "revision": 7,
  "casterId": 11,
  "name": "結界",
  "centerX": -2,
  "centerY": 0,
  "radius": 3,
  "remainingTurns": null
}
```

同名・同一範囲でも新しい効果として登録する。座標と半径の単位はm。

### 本文の項目定義

| 項目 | 対象 | 型 | 必須 | 制約・意味 |
|---|---|---|---|---|
| revision | A/B/C | int | 必須 | 0以上。操作の基準にした戦闘の版 |
| casterId | B/C | int | 必須 | 1以上。対象戦闘に所属する術者 |
| targetIds | B | int[] | 必須 | 同一戦闘のキャラクタID。1件以上、正の整数、重複不可 |
| name | B/C | string | 必須 | 1～100文字。空白のみ不可 |
| remainingTurns | B/C | int または null | 必須 | 1～999。永続は明示的にnullを送る。0とキー省略は不可 |
| description | B/C | string または null | 任意 | 最大1000文字 |
| centerX、centerY | C | int | 必須 | 0・負数も可 |
| radius | C | int | 必須 | 1以上 |

整数はすべてInt32。入力制約の実装は [Requests](../../Models/Requests) を参照。

## 3. 成功レスポンス

### 101｜200 OK

```json
{
  "requestId": "req-101",
  "timeStamp": "2026-12-29T00:00:00+00:00",
  "data": {
    "id": 1,
    "round": 3,
    "revision": 7,
    "groups": [{"id": 2, "name": "A", "status": 1}],
    "characters": [
      {"id": 11, "name": "アル", "groupId": 2},
      {"id": 12, "name": "ベル", "groupId": 2}
    ],
    "effects": [
      {"id": 41, "casterId": 11, "targetId": 12, "name": "防護", "remainingTurns": 2, "description": "防御力+2"}
    ],
    "fieldEffects": [
      {"id": 51, "casterId": 11, "name": "結界", "centerX": -2, "centerY": 0, "radius": 3, "remainingTurns": null, "description": null}
    ]
  }
}
```

| data の項目 | 型 | 内容 |
|---|---|---|
| id、round、revision | int | 戦闘ID、現在ラウンド（1以上）、版番号（0以上） |
| groups | object[] | id、name、status。0 未行動、1 行動中、2 行動済み |
| characters | object[] | id、name、groupId。groupId は groups の id |
| effects | object[] | id、casterId、targetId、name、remainingTurns、description。対象1人につき1行 |
| fieldEffects | object[] | id、casterId、name、centerX、centerY、radius、remainingTurns、description |

各配列はID昇順、0件なら空配列。ID類は整数、名称は文字列。効果の値と単位は入力定義に従う。casterId、targetId は characters の id。**204 No Content** は版が一致し本文なし。現在表示中の状態を維持する。

### 102～109｜200 OK

```json
{"requestId":"req-103","timeStamp":"2026-12-29T00:00:01+00:00"}
```

`requestId` はログ照合用の文字列、`timeStamp` はUTC日時。更新後のRevisionや採番IDは返さない。次の操作には101で再取得した値を使う。

## 4. エラー応答

```json
{
  "requestId": "req-104",
  "timeStamp": "2026-12-29T00:00:02+00:00",
  "errorCode": "REDO_HISTORY_NOT_FOUND",
  "errorMessage": "やり直せる操作がありません。"
}
```

| HTTP | errorCode | errorMessage | 対象 |
|---|---|---|---|
| 400 | `INVALID_REQUEST` | リクエストパラメータが不正です。 | 全API |
| 404 | `RESOURCE_NOT_FOUND` | 指定された戦闘が見つかりません。 | 101 |
| 409 | `CONFLICT` | 操作が競合しました。再実行してください。 | 102～109 |
| 400 | `INVALID_TRANSITION` | 現在の行動状態では手番を進められません。 | 105 |
| 400 | `RoundNotCompleted` | 行動済みでないキャラクタグループが存在します。 | 102 |
| 400 | `UNDO_HISTORY_NOT_FOUND` | 取り消せる操作がありません。 | 103 |
| 400 | `REDO_HISTORY_NOT_FOUND` | やり直せる操作がありません。 | 104 |
| 500 | `SERVER_ERROR` | サーバ内部でエラーが発生しました。 | 全API |

409では最新状態を取得し、対象が存在するか確認してから操作を選び直す。UNDO・REDOの対象なしは400。エラーコードの大文字・小文字は [Errors.cs](../../Constants/Errors.cs) に従う。
