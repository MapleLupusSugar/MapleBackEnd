namespace MapleBackEnd.Constants;

/// <summary>
/// 定数をまとめた列挙型
/// </summary>
public static class ConstantValues
{
    public const string CONNECTION_STRING_NAME = "MapleBackEndConnection";

    public const string API_ROUTE = "api/";

    public const string API_ID_ROUTE = "{id}";

    public const string API_MOVIE_DNS_ENDPOINT = "movie-dns";

    public const string API_MOVIE_STREAM_ENDPOINT = "stream";

    public const string API_TRPG_ROUTE = API_ROUTE + "trpg/";

    public const string API_TRPG_GROUPS_ROUTE = API_TRPG_ROUTE + "groups";
    public const string API_TRPG_EFFECTS_ROUTE = API_TRPG_ROUTE + "effects";
    public const string API_TRPG_FIELD_EFFECTS_ROUTE = API_TRPG_ROUTE + "field-effects";
    public const string API_TRPG_BATTLES_ROUTE = API_TRPG_ROUTE + "battles";

    public const string API_TRPG_ROUND_ROUTE = API_ID_ROUTE + "/round";
    public const string API_TRPG_UNDO_ROUTE = API_ID_ROUTE + "/undo";
    public const string API_TRPG_REDO_ROUTE = API_ID_ROUTE + "/redo";

    public static class RouteName
    {
        public const string GET_STREAM_URL = "GetStreamUrl";
        public const string GET_MOVIE_STREAM = "GetMovieStream";

        public const string TRPG_TRANSIT_STATUS = "TrpgTransitStatus";
        public const string TRPG_ADD_EFFECT = "TrpgAddEffect";
        public const string TRPG_DELETE_EFFECT = "TrpgDeleteEffect";
        public const string TRPG_ADD_FIELD_EFFECT = "TrpgAddFieldEffect";
        public const string TRPG_DELETE_FIELD_EFFECT = "TrpgDeleteFieldEffect";
        public const string TRPG_GET_BATTLE_STATE = "TrpgGetBattleState";
        public const string TRPG_INCREMENT_ROUND = "TrpgIncrementRound";
        public const string TRPG_UNDO = "TrpgUndo";
        public const string TRPG_REDO = "TrpgRedo";
    }

    public static class ExceptionMessage
    {
        public const string NO_CONNECTION_STRING = "DB接続文字列が設定されていません。";

        public const string HTTP_CONTEXT_NONE = "HttpContextを取得できませんでした。";

        public const string CANT_MAKE_MOVIE_URL = "動画配信先URLの生成に失敗しました。";

        public const string BATTLE_TRANSACTION_REQUIRED = "戦闘情報の更新にはDBトランザクションが必要です。";

        public const string BATTLE_UPDATE_ROW_COUNT_INVALID = "戦闘情報の更新件数が1件ではありません。";

        public const string EFFECT_TRANSACTION_REQUIRED = "効果の更新にはDBトランザクションが必要です。";

        public const string FIELD_EFFECT_TRANSACTION_REQUIRED = "フィールド効果の更新にはDBトランザクションが必要です。";

        public const string GROUP_TRANSACTION_REQUIRED = "グループの行動状態更新にはDBトランザクションが必要です。";

        public const string GROUP_UPDATE_ROW_COUNT_INVALID = "グループの更新件数が想定件数と一致しません。";

        public const string GROUP_IDS_MISMATCH = "復元対象のグループIDが指定戦闘の所属グループと一致しません。";

        public const string GROUP_STATUS_INVALID = "復元先の行動状態が不正、または行動中のグループが複数あります。";

        public const string TRANSACTION_ALREADY_ACTIVE = "既にDBトランザクションが開始されています。";

        public const string TRANSACTION_NOT_ACTIVE = "このTransactionManagerで開始したDBトランザクションがありません。";

        public const string TRANSACTION_MANAGER_DISPOSED = "破棄済みのTransactionManagerは使用できません。";
    }
    
}

