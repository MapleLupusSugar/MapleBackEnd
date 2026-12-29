SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 既存データ削除（外部キー制約を考慮）
    DELETE FROM dbo.OPERATION_HISTORY;
    DELETE FROM dbo.EFFECT;
    DELETE FROM dbo.FIELD_EFFECT;
    DELETE FROM dbo.CHARACTER;
    DELETE FROM dbo.CHARACTER_GROUP;
    DELETE FROM dbo.BATTLE;

    -- 戦闘作成
    SET IDENTITY_INSERT dbo.BATTLE ON;

    INSERT INTO dbo.BATTLE (ID, ROUND, REVISION)
    VALUES (1, 1, 0);

    SET IDENTITY_INSERT dbo.BATTLE OFF;

    -- グループ作成

    INSERT INTO dbo.CHARACTER_GROUP
        (ID, BATTLE_ID, NAME, STATUS)
    VALUES
        (1, 1, N'グループA', 0),
        (2, 1, N'グループB', 0),
        (3, 1, N'グループC', 0);


    -- キャラクタ作成

    INSERT INTO dbo.CHARACTER
        (ID, NAME, GROUP_ID)
    VALUES
        (1, N'キャラクタA', 1),
        (2, N'キャラクタB', 1),
        (3, N'キャラクタC', 2),
        (4, N'キャラクタD', 3);


    COMMIT TRANSACTION;

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;