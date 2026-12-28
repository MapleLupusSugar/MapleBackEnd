namespace MapleBackEnd.Constants;

/// <summary>
/// エラーコード、メッセージ管理用クラス
/// </summary>
public static class Errors
{
    public static readonly ErrorDefinition InvalidRequest
        = new ("INVALID_REQUEST", "リクエストパラメータが不正です。");

    public static readonly ErrorDefinition InvalidMovieId
        = new ("INVALID_MOVIE_ID", "動画IDが不正です。");

    public static readonly ErrorDefinition MovieNotFound
        = new ("MOVIE_NOT_FOUND", "動画が見つかりません。");

    public static readonly ErrorDefinition BattleNotFound
        = new ("RESOURCE_NOT_FOUND", "指定された戦闘が見つかりません。");

    public static readonly ErrorDefinition ConflictRevision
        = new ("CONFLICT", "操作が競合しました。再実行してください。");

    public static readonly ErrorDefinition InvalidTransition
        = new ("INVALID_TRANSITION", "現在の行動状態では手番を進められません。");

    public static readonly ErrorDefinition RoundNotCompleted
        = new ("RoundNotCompleted", "行動済みでないキャラクタグループが存在します。");

    public static readonly ErrorDefinition UndoHistoryNotFound
        = new ("UNDO_HISTORY_NOT_FOUND", "取り消せる操作がありません。");

    public static readonly ErrorDefinition RedoHistoryNotFound
        = new ("REDO_HISTORY_NOT_FOUND", "やり直せる操作がありません。");

    public static readonly ErrorDefinition InternalServerError
        = new ("SERVER_ERROR", "サーバ内部でエラーが発生しました。");
}