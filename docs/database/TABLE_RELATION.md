# TRPG戦闘管理 DBリレーション図

```mermaid
erDiagram
    BATTLE ||--o{ CHARACTER_GROUP : contains
    BATTLE ||--o{ OPERATION_HISTORY : records
    CHARACTER_GROUP ||--o{ CHARACTER : contains
    CHARACTER ||--o{ EFFECT : casts
    CHARACTER ||--o{ EFFECT : receives
    CHARACTER ||--o{ FIELD_EFFECT : casts

    BATTLE {
        int ID PK
        int ROUND
        int REVISION
    }

    CHARACTER_GROUP {
        int ID PK
        int BATTLE_ID FK
        nvarchar(32) NAME UK
        tinyint STATUS
    }

    CHARACTER {
        int ID PK
        nvarchar(32) NAME UK
        int GROUP_ID FK
    }

    EFFECT {
        int ID PK
        int CASTER_ID FK
        int TARGET_ID FK
        nvarchar(100) NAME
        int REMAINING_TURNS
        nvarchar(1000) DESCRIPTION
    }

    FIELD_EFFECT {
        int ID PK
        int CASTER_ID FK
        nvarchar(100) NAME
        int CENTER_X
        int CENTER_Y
        int RADIUS
        int REMAINING_TURNS
        nvarchar(1000) DESCRIPTION
    }

    OPERATION_HISTORY {
        int ID PK
        int BATTLE_ID FK
        nvarchar(1000) OPERATION_DESCRIPTION
        nvarchar(MAX) BEFORE_SNAPSHOT
        nvarchar(MAX) AFTER_SNAPSHOT
        datetime2 CREATED_AT
        bit IS_UNDONE
    }
```