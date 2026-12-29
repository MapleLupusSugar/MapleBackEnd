# TRPG バフ管理｜テーブル定義書

[概要・責務](README.md) · [API IF](api.md) · [処理フロー](flows.md) · [テーブル定義](tables.md)

## データモデル

SQL Server、スキーマは dbo。各表の見出しから [DBQuery](../../DBQuery) の作成SQLを参照できる。列の「既定・採番」が — の場合、DDLで既定値を指定していない。NULL欄の「可」はNULLを格納できる列を示す。

```mermaid
erDiagram
    BATTLE ||--o{ CHARACTER_GROUP : "所属"
    BATTLE ||--o{ OPERATION_HISTORY : "操作"
    CHARACTER_GROUP ||--o{ CHARACTER : "構成員"
    CHARACTER ||--o{ EFFECT : "術者"
    CHARACTER ||--o{ EFFECT : "対象"
    CHARACTER ||--o{ FIELD_EFFECT : "術者"
```

- BATTLEからCHARACTER_GROUP、CHARACTER_GROUPからCHARACTERの2経路だけが親削除時に連鎖する。その他の外部キーはNO ACTION。履歴が残る戦闘や効果から参照中のキャラクタは、そのまま削除できない。
- EFFECTの術者と対象が同一戦闘に属することはServiceで確認する。DBの外部キーは各キャラクタの存在を保証する。
- IDENTITYは戦闘と履歴で使用する。残り4表は各表専用のSEQUENCEを既定値とする。いずれもINT、開始1、増分1、最小1、NO CACHE、NO CYCLE。通常登録ではIDを省略し、復元では元のIDを指定する。UNDO・REDOで採番を巻き戻さない。
- 作成順の一例は BATTLE → CHARACTER_GROUP → CHARACTER → EFFECT → FIELD_EFFECT → OPERATION_HISTORY。各SEQUENCEは既定値が参照するdboスキーマに作成する。

## [BATTLE](../../DBQuery/BATTLE.sql)｜戦闘

| 列名 | SQL型 | NULL | 既定・採番 | 意味 |
|---|---|---|---|---|
| ID | INTEGER | 不可 | IDENTITY(1,1) | 戦闘ID |
| ROUND | INTEGER | 不可 | 1 | 現在のラウンド。1以上 |
| REVISION | INTEGER | 不可 | 0 | 排他制御とポーリング用の版番号。0以上 |

| 制約・索引名 | 定義 |
|---|---|
| PK_BATTLE | `PRIMARY KEY (ID)` |
| CK_BATTLE_ROUND | `CHECK (ROUND >= 1)` |
| CK_BATTLE_REVISION | `CHECK (REVISION >= 0)` |

## [CHARACTER_GROUP](../../DBQuery/CHARACTER_GROUP.sql)｜手番グループ

| 列名 | SQL型 | NULL | 既定・採番 | 意味 |
|---|---|---|---|---|
| ID | INTEGER | 不可 | NEXT VALUE FOR dbo.SEQ_GROUP_ID | グループID |
| BATTLE_ID | INTEGER | 不可 | — | 所属戦闘 |
| NAME | NVARCHAR(32) | 不可 | — | 同一戦闘内で一意の名前 |
| STATUS | TINYINT | 不可 | 0 | 0 未行動、1 行動中、2 行動済み |

| 制約・索引名 | 定義 |
|---|---|
| PK_CHARACTER_GROUP | `PRIMARY KEY (ID)` |
| FK_CHARACTER_GROUP_BATTLE | `FOREIGN KEY (BATTLE_ID) REFERENCES dbo.BATTLE (ID) ON DELETE CASCADE` |
| UQ_CHARACTER_GROUP_BATTLE_ID_NAME | `UNIQUE (BATTLE_ID, NAME)` |
| CK_CHARACTER_GROUP_STATUS | `CHECK (STATUS IN (0, 1, 2))` |
| IX_CHARACTER_GROUP_BATTLE_ID | `INDEX (BATTLE_ID)` |
| UX_CHARACTER_GROUP_ACTING | `UNIQUE INDEX (BATTLE_ID) WHERE STATUS = 1` |

## [CHARACTER](../../DBQuery/CHARACTER.sql)｜キャラクタ

| 列名 | SQL型 | NULL | 既定・採番 | 意味 |
|---|---|---|---|---|
| ID | INTEGER | 不可 | NEXT VALUE FOR dbo.SEQ_CHARACTER_ID | キャラクタID |
| NAME | NVARCHAR(32) | 不可 | — | 同一グループ内で一意の名前 |
| GROUP_ID | INTEGER | 不可 | — | 所属グループ |

| 制約・索引名 | 定義 |
|---|---|
| PK_CHARACTER | `PRIMARY KEY (ID)` |
| UQ_CHARACTER_GROUP_ID_NAME | `UNIQUE (GROUP_ID, NAME)` |
| FK_CHARACTER_CHARACTER_GROUP | `FOREIGN KEY (GROUP_ID) REFERENCES dbo.CHARACTER_GROUP (ID) ON DELETE CASCADE` |
| IX_CHARACTER_GROUP_ID | `INDEX (GROUP_ID)` |

## [EFFECT](../../DBQuery/EFFECT.sql)｜キャラクタ効果

| 列名 | SQL型 | NULL | 既定・採番 | 意味 |
|---|---|---|---|---|
| ID | INTEGER | 不可 | NEXT VALUE FOR dbo.SEQ_EFFECT_ID | 効果ID |
| CASTER_ID | INTEGER | 不可 | — | 術者のキャラクタID |
| TARGET_ID | INTEGER | 不可 | — | 対象のキャラクタID |
| NAME | NVARCHAR(100) | 不可 | — | 対象ごとに一意の効果名 |
| REMAINING_TURNS | INTEGER | 可 | — | 1～999。NULLは永続 |
| DESCRIPTION | NVARCHAR(1000) | 可 | — | 効果の説明 |

| 制約・索引名 | 定義 |
|---|---|
| PK_EFFECT | `PRIMARY KEY (ID)` |
| FK_EFFECT_CASTER | `FOREIGN KEY (CASTER_ID) REFERENCES dbo.CHARACTER (ID)` |
| FK_EFFECT_TARGET | `FOREIGN KEY (TARGET_ID) REFERENCES dbo.CHARACTER (ID)` |
| UQ_EFFECT_TARGET_ID_NAME | `UNIQUE (TARGET_ID, NAME)` |
| CK_EFFECT_REMAINING_TURNS | `CHECK (REMAINING_TURNS BETWEEN 1 AND 999)` |
| IX_EFFECT_CASTER_ID | `INDEX (CASTER_ID)` |

## [FIELD_EFFECT](../../DBQuery/FIELD_EFFECT.sql)｜フィールド効果

| 列名 | SQL型 | NULL | 既定・採番 | 意味 |
|---|---|---|---|---|
| ID | INTEGER | 不可 | NEXT VALUE FOR dbo.SEQ_FIELD_EFFECT_ID | フィールド効果ID |
| CASTER_ID | INTEGER | 不可 | — | 術者のキャラクタID |
| NAME | NVARCHAR(100) | 不可 | — | 効果名。同名登録可 |
| CENTER_X | INTEGER | 不可 | — | 中心X座標（m） |
| CENTER_Y | INTEGER | 不可 | — | 中心Y座標（m） |
| RADIUS | INTEGER | 不可 | — | 半径（m）。正の整数 |
| REMAINING_TURNS | INTEGER | 可 | — | 1～999。NULLは永続 |
| DESCRIPTION | NVARCHAR(1000) | 可 | — | 効果の説明 |

| 制約・索引名 | 定義 |
|---|---|
| PK_FIELD_EFFECT | `PRIMARY KEY (ID)` |
| FK_FIELD_EFFECT_CASTER | `FOREIGN KEY (CASTER_ID) REFERENCES dbo.CHARACTER (ID)` |
| CK_FIELD_EFFECT_RADIUS | `CHECK (RADIUS > 0)` |
| CK_FIELD_EFFECT_REMAINING_TURNS | `CHECK (REMAINING_TURNS BETWEEN 1 AND 999)` |
| IX_FIELD_EFFECT_CASTER_ID | `INDEX (CASTER_ID)` |

## [OPERATION_HISTORY](../../DBQuery/OPERATION_HISTORY.sql)｜操作履歴

| 列名 | SQL型 | NULL | 既定・採番 | 意味 |
|---|---|---|---|---|
| ID | INTEGER | 不可 | IDENTITY(1,1) | 操作順を判定する履歴ID |
| BATTLE_ID | INTEGER | 不可 | — | 対象戦闘 |
| OPERATION_DESCRIPTION | NVARCHAR(1000) | 不可 | — | 操作内容の要約 |
| BEFORE_SNAPSHOT | NVARCHAR(MAX) | 不可 | — | 操作前の戦闘状態JSON |
| AFTER_SNAPSHOT | NVARCHAR(MAX) | 不可 | — | 操作後の戦闘状態JSON |
| CREATED_AT | DATETIME2 | 不可 | SYSUTCDATETIME() | 作成日時（UTC） |
| IS_UNDONE | BIT | 不可 | 0 | 0 適用済み、1 取り消し済み |

| 制約・索引名 | 定義 |
|---|---|
| PK_OPERATION_HISTORY | `PRIMARY KEY (ID)` |
| FK_OPERATION_HISTORY_BATTLE | `FOREIGN KEY (BATTLE_ID) REFERENCES dbo.BATTLE (ID)` |
| CK_OPERATION_HISTORY_BEFORE_SNAPSHOT | `CHECK (ISJSON(BEFORE_SNAPSHOT) = 1)` |
| CK_OPERATION_HISTORY_AFTER_SNAPSHOT | `CHECK (ISJSON(AFTER_SNAPSHOT) = 1)` |
| IX_OPERATION_HISTORY_BATTLE_ID | `INDEX (BATTLE_ID)` |
| IX_OPERATION_HISTORY_CREATED_AT | `INDEX (CREATED_AT)` |

## 復元と履歴の整合性

- UX_CHARACTER_GROUP_ACTING は行動中の行だけを対象に戦闘IDを一意にする。行動中が0件の状態も許容する。
- EFFECTは対象と名前の組で一意。複数対象への付与は対象数分の行に分かれる。FIELD_EFFECTは同じ術者・名前・位置でも複数行を保持できる。
- BEFORE_SNAPSHOT、AFTER_SNAPSHOT は [BattleStateDto](../../Models/Dtos/BattleStateDto.cs) のJSON。ルートは id、round、revision、groups、characters、effects、fieldEffects。HTTP応答の requestId、timeStamp、data は含めない。ISJSONはJSON形式を検査し、DTOへの変換はアプリケーションが行う。
- 取り消し順の判定にはCREATED_ATではなく戦闘内のID順を用いる。新しい通常操作が確定すると、その戦闘の取り消し済み行は物理削除される。詳細は [103・104の処理](flows.md) を参照。
