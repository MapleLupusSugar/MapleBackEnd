namespace MapleBackEnd.Constants;

/// <summary>
/// 定数をまとめた列挙型
/// </summary>
public static class ConstantValues
{
    public const string PROGRAM_CS_LOGGER = "MapleBackEnd.Validation";

    public const string CONNECTION_STRING_NAME = "MapleBackEndConnection";

    public const string API_ROUTE = "api/";

    public const string API_MOVIE_DNS_ENDPOINT = "movie-dns";

    public const string API_MOVIE_STREAM_ENDPOINT = "stream";

    public static class RouteName
    {
        public const string GET_STREAM_URL = "GetStreamUrl";
        public const string GET_MOVIE_STREAM = "GetMovieStream";
    }

    public static class ExceptionMessage
    {
        public const string NO_CONNECTION_STRING = "DB接続文字列が設定されていません。";

        public const string HTTP_CONTEXT_NONE = "HttpContextを取得できませんでした。";

        public const string CANT_MAKE_MOVIE_URL = "動画配信先URLの生成に失敗しました。";

        public const string BATTLE_TRANSACTION_REQUIRED = "戦闘情報の更新にはDBトランザクションが必要です。";

        public const string BATTLE_UPDATE_ROW_COUNT_INVALID = "戦闘情報の更新件数が1件ではありません。";
    }
    
}

