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

    public static readonly ErrorDefinition InternalServerError
        = new ("SERVER_ERROR", "サーバ内部でエラーが発生しました。");
}