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

    public const string API_TRPG_BATTLES_ROUTE = API_TRPG_ROUTE + "battles";
    public const string API_TRPG_BATTLE_ID_ROUTE = "{battleId}";
    private const string API_TRPG_BATTLE_ROUTE = API_TRPG_BATTLES_ROUTE + "/" + API_TRPG_BATTLE_ID_ROUTE;

    public const string API_TRPG_GROUPS_ROUTE = API_TRPG_BATTLE_ROUTE + "/groups";
    public const string API_TRPG_EFFECTS_ROUTE = API_TRPG_BATTLE_ROUTE + "/effects";
    public const string API_TRPG_FIELD_EFFECTS_ROUTE = API_TRPG_BATTLE_ROUTE + "/field-effects";

    public const string API_TRPG_GROUP_STATUS_ROUTE = "{groupId}/status";
    public const string API_TRPG_EFFECT_ID_ROUTE = "{effectId}";
    public const string API_TRPG_FIELD_EFFECT_ID_ROUTE = "{fieldEffectId}";

    public const string API_TRPG_ROUND_ROUTE = API_TRPG_BATTLE_ID_ROUTE + "/round";
    public const string API_TRPG_UNDO_ROUTE = API_TRPG_BATTLE_ID_ROUTE + "/undo";
    public const string API_TRPG_REDO_ROUTE = API_TRPG_BATTLE_ID_ROUTE + "/redo";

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

    /// <summary>
    /// APIを識別する固定のログ用ID。未登録のエンドポイントは0とする。
    /// </summary>
    public static class ApiId
    {
        public const int UNKNOWN = 0;
        public const int GET_STREAM_URL = 201;
        public const int GET_MOVIE_STREAM = 202;
        public const int TRPG_GET_BATTLE_STATE = 101;
        public const int TRPG_INCREMENT_ROUND = 102;
        public const int TRPG_UNDO = 103;
        public const int TRPG_REDO = 104;
        public const int TRPG_TRANSIT_STATUS = 105;
        public const int TRPG_ADD_EFFECT = 106;
        public const int TRPG_DELETE_EFFECT = 107;
        public const int TRPG_ADD_FIELD_EFFECT = 108;
        public const int TRPG_DELETE_FIELD_EFFECT = 109;

        public static int FromRouteName(string? routeName) => routeName switch
        {
            RouteName.GET_STREAM_URL => GET_STREAM_URL,
            RouteName.GET_MOVIE_STREAM => GET_MOVIE_STREAM,
            RouteName.TRPG_GET_BATTLE_STATE => TRPG_GET_BATTLE_STATE,
            RouteName.TRPG_INCREMENT_ROUND => TRPG_INCREMENT_ROUND,
            RouteName.TRPG_UNDO => TRPG_UNDO,
            RouteName.TRPG_REDO => TRPG_REDO,
            RouteName.TRPG_TRANSIT_STATUS => TRPG_TRANSIT_STATUS,
            RouteName.TRPG_ADD_EFFECT => TRPG_ADD_EFFECT,
            RouteName.TRPG_DELETE_EFFECT => TRPG_DELETE_EFFECT,
            RouteName.TRPG_ADD_FIELD_EFFECT => TRPG_ADD_FIELD_EFFECT,
            RouteName.TRPG_DELETE_FIELD_EFFECT => TRPG_DELETE_FIELD_EFFECT,
            _ => UNKNOWN
        };
    }

    public static class ExceptionMessage
    {
        public const string NO_CONNECTION_STRING = "DB接続文字列が設定されていません。";

        public const string HTTP_CONTEXT_NONE = "HttpContextを取得できませんでした。";

        public const string CANT_MAKE_MOVIE_URL = "動画配信先URLの生成に失敗しました。";

        public const string BATTLE_TRANSACTION_REQUIRED = "戦闘情報の更新にはDBトランザクションが必要です。";

        public const string BATTLE_STATE_TRANSACTION_REQUIRED = "戦闘状態の取得・復元にはDBトランザクションが必要です。";

        public const string BATTLE_STATE_NOT_FOUND = "存在確認済みの戦闘状態を取得できませんでした。";

        public const string BATTLE_SNAPSHOT_ID_MISMATCH = "復元対象とスナップショットの戦闘IDが一致しません。";
        public const string BATTLE_SNAPSHOT_NULL = "戦闘スナップショットがnullです。";
        public const string BATTLE_SNAPSHOT_NULL_ELEMENT = "戦闘スナップショットの配列にnullが含まれています。";

        public const string TRANSIT_STATUS_RESULT_INVALID = "手番遷移サービスの戻り値が不正です。";

        public const string INCREMENT_ROUND_RESULT_INVALID = "ラウンド進行サービスの戻り値が不正です。";
        public const string RESTORE_RESULT_INVALID = "戦闘状態復元サービスの戻り値が不正です。";
        public const string EFFECT_RESULT_INVALID = "キャラクタ効果サービスの戻り値が不正です。";
        public const string FIELD_EFFECT_RESULT_INVALID = "フィールド効果サービスの戻り値が不正です。";
        public const string FIELD_EFFECT_INSERT_FAILED = "フィールド効果を1件登録できませんでした。";

        public const string BATTLE_STATE_RESULT_INVALID = "戦闘状態取得サービスの戻り値が不正です。";

        public const string BATTLE_UPDATE_ROW_COUNT_INVALID = "戦闘情報の更新件数が1件ではありません。";

        public const string EFFECT_TRANSACTION_REQUIRED = "効果の更新にはDBトランザクションが必要です。";

        public const string FIELD_EFFECT_TRANSACTION_REQUIRED = "フィールド効果の更新にはDBトランザクションが必要です。";

        public const string OPERATION_HISTORY_UPDATE_FAILED = "操作履歴の取り消し状態を更新できませんでした。";
        public const string OPERATION_HISTORY_TRANSACTION_REQUIRED = "操作履歴の取得・更新にはDBトランザクションが必要です。";
        public const string GROUP_TRANSACTION_REQUIRED = "グループの行動状態更新にはDBトランザクションが必要です。";

        public const string GROUP_UPDATE_ROW_COUNT_INVALID = "グループの更新件数が想定件数と一致しません。";

        public const string GROUP_IDS_MISMATCH = "復元対象のグループIDが指定戦闘の所属グループと一致しません。";

        public const string GROUP_STATUS_INVALID = "復元先の行動状態が不正、または行動中のグループが複数あります。";

        public const string TRANSACTION_ALREADY_ACTIVE = "既にDBトランザクションが開始されています。";

        public const string TRANSACTION_NOT_ACTIVE = "このTransactionManagerで開始したDBトランザクションがありません。";

        public const string TRANSACTION_MANAGER_DISPOSED = "破棄済みのTransactionManagerは使用できません。";
    }
    
    public static class HistoryMessage
    {
        public const string ADD_ROUND = "ラウンド更新 {0}->{1}";

        public const string TRANSIT_STATUS = "{0} 手番{1}";

        public const string ADD_EFFECT = "効果付与 {0} {1}->{2}";

        public const string DELETE_EFFECT = "効果剥奪 {0} {1}";

        public const string ADD_FIELD_EFFECT = "フィールド効果付与 {0} 術者:{1} 中心:({2},{3}) 半径:{4}m";

        public const string DELETE_FIELD_EFFECT = "フィールド効果剥奪 {0} ID:{1}";

        public const string TURN_START = "開始";

        public const string TURN_END = "終了";
    }

    /// <summary>
    /// 操作を拒否した際にログのReasonへ出力する値。
    /// </summary>
    public static class LogReason
    {
        public const string REVISION_UPDATE_REJECTED = "RevisionUpdateRejected";
        public const string GROUP_NOT_IN_BATTLE = "GroupNotInBattle";
        public const string ANOTHER_GROUP_ACTIVE = "AnotherGroupActive";
        public const string CHARACTER_NOT_IN_BATTLE = "CharacterNotInBattle";
        public const string EFFECT_NOT_IN_BATTLE = "EffectNotInBattle";
        public const string NO_ROWS_DELETED = "NoRowsDeleted";
        public const string CASTER_NOT_IN_BATTLE = "CasterNotInBattle";
        public const string FIELD_EFFECT_NOT_IN_BATTLE = "FieldEffectNotInBattle";
    }
}

