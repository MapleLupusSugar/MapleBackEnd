using MapleBackEnd.Utils;
using Microsoft.Extensions.Logging;

namespace MapleBackEnd.Constants;

/// <summary>
/// ログ定義クラス
/// </summary>
public static class LogConstant
{
    //ID
    /*
    1000～1999	HTTP・Middleware関連
    2000～2999	Controller関連
    3000～3999	Service関連
    4000～4999	Repository・DB関連
    5000～5999	ファイル・動画配信関連
    6000～6999	認証・認可関連
    7000～7999	予備
    8000～8999	予備
    9000～9999	共通例外・システム障害関連
    */

<<<<<<< HEAD
    #region HTTP・Middleware関連

    /// <summary>
    /// リクエスト開始
    /// </summary>
    /// <param name="method">リクエストHTTPメソッド</param>
    /// <param name="path">APIエンドポイント</param>
    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "リクエスト開始 Method:{Method} Path:{Path}")]
    public static partial void RequestStarted(
        this ILogger logger,
        string method,
        string path
    );

    /// <summary>
    /// リクエスト終了
    /// </summary>
    /// <param name="statusCode">応答のHTTPステータスコード</param>
    /// <param name="elapsedMs">リクエスト開始からの経過時間（ミリ秒）</param>
    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Information,
        Message = "リクエスト終了 StatusCode:{StatusCode} ElapsedMs:{ElapsedMs}")]
    public static partial void RequestFinished(
        this ILogger logger,
        int statusCode,
        long elapsedMs
    );

    /// <summary>
    /// モデル検証に失敗したアクションを記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Debug,
        Message = "リクエスト不良 Action:{Action}")]
    public static partial void RequestInvalid(
        this ILogger logger,
        string? action
    );

    /// <summary>
    /// クライアント切断による中断時に、応答の開始状況と経過時間を記録する。
    /// </summary>
    [LoggerMessage(
    EventId = 1004,
    Level = LogLevel.Information,
    Message = "リクエスト中断 StatusCode:{StatusCode} HasStarted:{HasStarted} ElapsedMs:{ElapsedMs}")]
    public static partial void RequestStop(
    this ILogger logger,
    int statusCode,
    bool hasStarted,
    long elapsedMs
);

    /// <summary>
    /// 処理できなかった例外を再送出する直前に、HTTP応答の状態を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 1005,
        Level = LogLevel.Error,
        Message = "リクエスト異常終了 StatusCode:{StatusCode} HasStarted:{HasStarted} ElapsedMs:{ElapsedMs}")]
    public static partial void RequestFailed(
        this ILogger logger,
        int statusCode,
        bool hasStarted,
        long elapsedMs
    );

    /// <summary>
    /// 応答の生成に必要なリクエストIDを取得できず、例外を送出する直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 1006,
        Level = LogLevel.Error,
        Message = "応答生成時にリクエストIDを取得できませんでした。")]
    public static partial void RequestIdUnavailable(this ILogger logger);

    #endregion

    #region Controller関連

    /// <summary>
    /// 動画情報取得API Controller-Resolveメソッド開始
    /// </summary>
    /// <param name="movieId">動画ID</param>
    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Controller-Resolve開始 MovieId:{MovieId}")]
    public static partial void ControllerResolveStarted(
        this ILogger logger,
        Guid movieId
    );

    /// <summary>
    /// 動画情報取得API Controller-動画IDが空
    /// </summary>
    [LoggerMessage(
        EventId = 2002,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Controller-Resolve 動画IDが空")]
    public static partial void ControllerResolveEmptyId(
        this ILogger logger
    );

    /// <summary>
    /// 動画情報取得API Controller-動画ID検証完了
    /// </summary>
    [LoggerMessage(
        EventId = 2003,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Controller-Resolve 動画ID検証完了")]
    public static partial void ControllerResolveValidId(
        this ILogger logger
    );

    /// <summary>
    /// 動画情報取得API Controller-動画存在しない
    /// </summary>
    [LoggerMessage(
        EventId = 2004,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Controller-Resolve 動画が存在しない")]
    public static partial void ControllerResolveNoMovie(
        this ILogger logger
    );

    /// <summary>
    /// 動画情報取得アクションが応答を返す直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 2005,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Controller-Resolve完了")]
    public static partial void ControllerResolveFinished(
        this ILogger logger
    );

    /// <summary>
    /// 動画配信アクションの開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 2006,
        Level = LogLevel.Debug,
        Message = "動画配信API Controller-Foobar開始")]
    public static partial void ControllerStreamStarted(this ILogger logger);

    /// <summary>
    /// 動画配信アクションが応答を返す直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 2007,
        Level = LogLevel.Debug,
        Message = "動画配信API Controller-Foobar完了")]
    public static partial void ControllerStreamFinished(this ILogger logger);

    /// <summary>
    /// 戦闘状態取得アクションの開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 2008,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得API Controller-GetBattleState 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}")]
    public static partial void ControllerGetBattleStateStarted(this ILogger logger, int battleId, int? requestedRevision);

    /// <summary>
    /// 戦闘状態取得アクションの結果を応答返却前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 2009,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得API Controller-GetBattleState 完了 BattleId:{BattleId} ResultKind:{ResultKind}")]
    public static partial void ControllerGetBattleStateFinished(this ILogger logger, int battleId, string resultKind);

    /// <summary>
    /// 戦闘状態取得サービスから想定外の戻り値を受け取った場合に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 2010,
        Level = LogLevel.Error,
        Message = "戦闘状態取得API Controller-GetBattleState 戻り値不正 BattleId:{BattleId} ResultKind:{ResultKind} HasResponseData:{HasResponseData}")]
    public static partial void ControllerGetBattleStateInvalidResult(
        this ILogger logger, int battleId, string resultKind, bool hasResponseData);

    [LoggerMessage(
        EventId = 2011,
        Level = LogLevel.Debug,
        Message = "手番遷移 Controller-TransitStatus 開始 BattleId:{BattleId} GroupId:{GroupId} RequestedRevision:{RequestedRevision}")]
    public static partial void ControllerTransitStatusStarted(
        this ILogger logger, int battleId, int groupId, int requestedRevision);

    [LoggerMessage(
        EventId = 2012,
        Level = LogLevel.Debug,
        Message = "手番遷移 Controller-TransitStatus 終了 BattleId:{BattleId} GroupId:{GroupId} ResultKind:{ResultKind}")]
    public static partial void ControllerTransitStatusFinished(
        this ILogger logger, int battleId, int groupId, string resultKind);

    [LoggerMessage(
        EventId = 2013,
        Level = LogLevel.Error,
        Message = "手番遷移 Controller-TransitStatus 戻り値不正 BattleId:{BattleId} GroupId:{GroupId} ResultKind:{ResultKind}")]
    public static partial void ControllerTransitStatusInvalidResult(
        this ILogger logger, int battleId, int groupId, string resultKind);

    [LoggerMessage(
        EventId = 2014,
        Level = LogLevel.Error,
        Message = "ラウンド進行 Controller-IncrementRound 戻り値不正 BattleId:{BattleId} ResultKind:{ResultKind}")]
    public static partial void ControllerIncrementRoundInvalidResult(
        this ILogger logger, int battleId, string resultKind);

    [LoggerMessage(
        EventId = 2015,
        Level = LogLevel.Debug,
        Message = "ラウンド進行 Controller-IncrementRound 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}")]
    public static partial void ControllerIncrementRoundStarted(
        this ILogger logger, int battleId, int requestedRevision);

    [LoggerMessage(
        EventId = 2016,
        Level = LogLevel.Debug,
        Message = "ラウンド進行 Controller-IncrementRound 終了 BattleId:{BattleId} ResultKind:{ResultKind}")]
    public static partial void ControllerIncrementRoundFinished(
        this ILogger logger, int battleId, string resultKind);

    #endregion

    #region Service関連

    /// <summary>
    /// 動画情報取得API Service-ResolveMovieInfoAsync 開始
    /// </summary>
    /// <param name="movieId">動画ID</param>
    [LoggerMessage(
        EventId = 3001,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Service-ResolveMovieInfoAsync 開始 Id:{MovieId}")]
    public static partial void ServiceResolveStarted(
        this ILogger logger,
        Guid movieId
    );

    /// <summary>
    /// 動画情報取得API Service-ResolveMovieInfoAsync 配信先URL生成開始
    /// </summary>
    /// <param name="movieId">動画ID</param>
    [LoggerMessage(
        EventId = 3002,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Service-ResolveMovieInfoAsync 配信先URL生成開始 Id:{MovieId}")]
    public static partial void ServiceResolveMakeUrl(
        this ILogger logger,
        Guid movieId
    );

    /// <summary>
    /// 配信先URLを生成できず、例外を送出する直前に対象の動画IDを記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3003,
        Level = LogLevel.Error,
        Message = "動画配信先URL生成失敗 MovieId:{MovieId}")]
    public static partial void ServiceResolveUrlFail(this ILogger logger, Guid movieId);

    /// <summary>
    /// 動画情報取得API Service-ResolveMovieInfoAsync 完了
    /// </summary>
    [LoggerMessage(
        EventId = 3004,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Service-ResolveMovieInfoAsync 完了")]
    public static partial void ServiceResolveFinished(
        this ILogger logger
    );

    /// <summary>
    /// 動画が見つからず、配信先URLの生成を省略する場合に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3005,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Service-ResolveMovieInfoAsync 動画なし MovieId:{MovieId}")]
    public static partial void ServiceResolveNoMovie(this ILogger logger, Guid movieId);

    /// <summary>
    /// 戦闘状態取得サービスの開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3006,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得 Service-GetBattleData 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}")]
    public static partial void ServiceGetBattleDataStarted(this ILogger logger, int battleId, int? requestedRevision);

    /// <summary>
    /// リクエストとDBのREVISIONを記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3007,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得 Service-GetBattleData REVISION確認 BattleId:{BattleId} RequestedRevision:{RequestedRevision} CurrentRevision:{CurrentRevision}")]
    public static partial void ServiceGetBattleDataRevisionChecked(
        this ILogger logger, int battleId, int? requestedRevision, int? currentRevision);

    /// <summary>
    /// 戦闘状態DTOからレスポンスデータへの変換開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3008,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得 Service-GetBattleData レスポンスデータ変換開始 BattleId:{BattleId}")]
    public static partial void ServiceGetBattleDataMappingStarted(this ILogger logger, int battleId);

    /// <summary>
    /// 戦闘状態取得サービスの結果を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3009,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得 Service-GetBattleData 終了 BattleId:{BattleId} ResultKind:{ResultKind}")]
    public static partial void ServiceGetBattleDataFinished(this ILogger logger, int battleId, string resultKind);

    /// <summary>
    /// 戦闘状態の取得中に発生した例外を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 3010,
        Level = LogLevel.Error,
        Message = "戦闘状態取得 Service-GetBattleData 失敗 BattleId:{BattleId}")]
    public static partial void ServiceGetBattleDataFailed(this ILogger logger, int battleId, Exception exception);

    [LoggerMessage(
        EventId = 3011,
        Level = LogLevel.Debug,
        Message = "手番遷移 Service-TransitStatus 開始 BattleId:{BattleId} GroupId:{GroupId} RequestedRevision:{RequestedRevision}")]
    public static partial void ServiceTransitStatusStarted(
        this ILogger logger, int battleId, int groupId, int requestedRevision);

    [LoggerMessage(
        EventId = 3012,
        Level = LogLevel.Debug,
        Message = "手番遷移 Service-TransitStatus 拒否・取消完了 BattleId:{BattleId} GroupId:{GroupId} ResultKind:{ResultKind} Reason:{Reason}")]
    public static partial void ServiceTransitStatusRejected(
        this ILogger logger, int battleId, int groupId, string resultKind, string reason);

    [LoggerMessage(
        EventId = 3013,
        Level = LogLevel.Debug,
        Message = "手番遷移 Service-TransitStatus 行動状態更新 BattleId:{BattleId} GroupId:{GroupId} IsTurnStart:{IsTurnStart}")]
    public static partial void ServiceTransitStatusChanged(
        this ILogger logger, int battleId, int groupId, bool isTurnStart);

    [LoggerMessage(
        EventId = 3014,
        Level = LogLevel.Debug,
        Message = "手番遷移 Service-TransitStatus 確定完了 BattleId:{BattleId} GroupId:{GroupId} Revision:{Revision}")]
    public static partial void ServiceTransitStatusFinished(
        this ILogger logger, int battleId, int groupId, int revision);

    [LoggerMessage(
        EventId = 3015,
        Level = LogLevel.Error,
        Message = "手番遷移 Service-TransitStatus 失敗 BattleId:{BattleId} GroupId:{GroupId} RequestedRevision:{RequestedRevision}")]
    public static partial void ServiceTransitStatusFailed(
        this ILogger logger, int battleId, int groupId, int requestedRevision, Exception exception);

    [LoggerMessage(
        EventId = 3016,
        Level = LogLevel.Debug,
        Message = "手番遷移 Service-TransitStatus 更新0件のため取消 BattleId:{BattleId} GroupId:{GroupId}")]
    public static partial void ServiceTransitStatusNoRowsUpdated(this ILogger logger, int battleId, int groupId);

    [LoggerMessage(
        EventId = 3017,
        Level = LogLevel.Debug,
        Message = "ラウンド進行 Service-AddRound 開始 BattleId:{BattleId} RequestedRevision:{RequestedRevision}")]
    public static partial void ServiceAddRoundStarted(
        this ILogger logger, int battleId, int requestedRevision);

    [LoggerMessage(
        EventId = 3018,
        Level = LogLevel.Debug,
        Message = "ラウンド進行 Service-AddRound 拒否 BattleId:{BattleId} ResultKind:{ResultKind}")]
    public static partial void ServiceAddRoundRejected(
        this ILogger logger, int battleId, string resultKind);

    [LoggerMessage(
        EventId = 3019,
        Level = LogLevel.Debug,
        Message = "ラウンド進行 Service-AddRound 完了 BattleId:{BattleId} BeforeRound:{BeforeRound} AfterRound:{AfterRound} Revision:{Revision}")]
    public static partial void ServiceAddRoundFinished(
        this ILogger logger, int battleId, int beforeRound, int afterRound, int revision);

    [LoggerMessage(
        EventId = 3020,
        Level = LogLevel.Error,
        Message = "ラウンド進行 Service-AddRound 失敗 BattleId:{BattleId} RequestedRevision:{RequestedRevision}")]
    public static partial void ServiceAddRoundFailed(
        this ILogger logger, int battleId, int requestedRevision, Exception exception);

    #endregion

    #region Repository・DB関連

    /// <summary>
    /// 動画IDによる検索の開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4001,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Repository-GetMovieFromId 開始 id:{MovieId}")]
    public static partial void RepositoryGetMovieFromIdStarted(
        this ILogger logger,
        Guid movieId
    );

    /// <summary>
    /// 動画の検索完了時に、該当レコードの有無を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4002,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Repository-GetMovieFromId 完了 MovieId:{MovieId} Found:{IsFound}")]
    public static partial void RepositoryGetMovieFromIdFinished(
        this ILogger logger,
        Guid movieId,
        bool isFound
    );

    /// <summary>
    /// DB接続文字列が未設定の場合に、例外送出前に設定名だけを記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4003,
        Level = LogLevel.Error,
        Message = "DB接続文字列が未設定です。設定名:{ConnectionName}")]
    public static partial void ConnectionStringMissing(this ILogger logger, string connectionName);

    /// <summary>
    /// 戦闘情報取得開始
    /// </summary>
    [LoggerMessage(
        EventId = 4004,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-GetFromId 開始 BattleId:{BattleId}")]
    public static partial void RepositoryGetBattleFromIdStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// 戦闘情報取得完了
    /// </summary>
    [LoggerMessage(
        EventId = 4005,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-GetFromId 完了 BattleId:{BattleId} Found:{IsFound}")]
    public static partial void RepositoryGetBattleFromIdFinished(
        this ILogger logger,
        int battleId,
        bool isFound
    );

    /// <summary>
    /// ラウンド加算開始
    /// </summary>
    [LoggerMessage(
        EventId = 4006,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-IncrementRound 開始 BattleId:{BattleId}")]
    public static partial void RepositoryIncrementRoundStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// REVISION加算開始
    /// </summary>
    [LoggerMessage(
        EventId = 4007,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-IncrementRevision 開始 BattleId:{BattleId}")]
    public static partial void RepositoryIncrementRevisionStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// ラウンド復元開始
    /// </summary>
    [LoggerMessage(
        EventId = 4008,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-SetRound 開始 BattleId:{BattleId} Round:{Round}")]
    public static partial void RepositorySetRoundStarted(
        this ILogger logger,
        int battleId,
        int round
    );

    /// <summary>
    /// 戦闘更新SQL完了（コミット完了ではない）
    /// </summary>
    [LoggerMessage(
        EventId = 4009,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-{Operation} 更新SQL完了 BattleId:{BattleId} AffectedRows:{AffectedRows}")]
    public static partial void RepositoryBattleUpdateFinished(
        this ILogger logger,
        string operation,
        int battleId,
        int affectedRows
    );

    /// <summary>
    /// トランザクション未開始による例外送出直前
    /// </summary>
    [LoggerMessage(
        EventId = 4010,
        Level = LogLevel.Error,
        Message = "戦闘情報 Repository-{Operation} トランザクションなし BattleId:{BattleId}")]
    public static partial void RepositoryBattleTransactionMissing(
        this ILogger logger,
        string operation,
        int battleId
    );

    /// <summary>
    /// 更新件数不正による例外送出直前
    /// </summary>
    [LoggerMessage(
        EventId = 4011,
        Level = LogLevel.Error,
        Message = "戦闘情報 Repository-{Operation} 更新件数不正 BattleId:{BattleId} AffectedRows:{AffectedRows}")]
    public static partial void RepositoryBattleUnexpectedRows(
        this ILogger logger,
        string operation,
        int battleId,
        int affectedRows
    );

    /// <summary>
    /// キャラクタIDによる検索開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4012,
        Level = LogLevel.Debug,
        Message = "キャラクタ取得開始 CharacterId:{CharacterId}")]
    public static partial void GetCharacterStarted(
        this ILogger logger,
        int characterId
    );

    /// <summary>
    /// キャラクタの検索結果の有無を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4013,
        Level = LogLevel.Debug,
        Message = "キャラクタ取得完了 CharacterId:{CharacterId} Found:{Found}")]
    public static partial void GetCharacterFinished(
        this ILogger logger,
        int characterId,
        bool found
    );

    /// <summary>
    /// 指定グループに所属するキャラクタの一覧取得開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4014,
        Level = LogLevel.Debug,
        Message = "グループ所属キャラクタ一覧取得開始 GroupId:{GroupId}")]
    public static partial void GetCharactersStarted(
        this ILogger logger,
        int groupId
    );

    /// <summary>
    /// 指定グループから取得したキャラクタ数を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4015,
        Level = LogLevel.Debug,
        Message = "グループ所属キャラクタ一覧取得完了 GroupId:{GroupId} Count:{Count}")]
    public static partial void GetCharactersFinished(
        this ILogger logger,
        int groupId,
        int count
    );

    /// <summary>
    /// グループIDによる検索開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4016,
        Level = LogLevel.Debug,
        Message = "グループ取得開始 GroupId:{GroupId}")]
    public static partial void GetCharacterGroupStarted(
        this ILogger logger,
        int groupId
    );

    /// <summary>
    /// グループの検索結果の有無を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4017,
        Level = LogLevel.Debug,
        Message = "グループ取得完了 GroupId:{GroupId} Found:{Found}")]
    public static partial void GetCharacterGroupFinished(
        this ILogger logger,
        int groupId,
        bool found
    );

    /// <summary>
    /// 指定戦闘に所属するグループの一覧取得開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4018,
        Level = LogLevel.Debug,
        Message = "戦闘所属グループ一覧取得開始 BattleId:{BattleId}")]
    public static partial void GetCharacterGroupsStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// 指定戦闘から取得したグループ数を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4019,
        Level = LogLevel.Debug,
        Message = "戦闘所属グループ一覧取得完了 BattleId:{BattleId} Count:{Count}")]
    public static partial void GetCharacterGroupsFinished(
        this ILogger logger,
        int battleId,
        int count
    );

    /// <summary>
    /// 行動状態を1段階進める処理の開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4020,
        Level = LogLevel.Debug,
        Message = "行動状態遷移開始 GroupId:{GroupId}")]
    public static partial void GroupTransitionStarted(
        this ILogger logger,
        int groupId
    );

    /// <summary>
    /// Undo・Redoによる行動状態の復元開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4021,
        Level = LogLevel.Debug,
        Message = "行動状態復元開始 BattleId:{BattleId}")]
    public static partial void GroupRestoreStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// 戦闘内の全グループを未行動に戻す処理の開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4022,
        Level = LogLevel.Debug,
        Message = "行動状態初期化開始 BattleId:{BattleId}")]
    public static partial void GroupResetStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// 復元先の状態と所属グループIDの照合を終えた時点の対象件数を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4023,
        Level = LogLevel.Debug,
        Message = "復元対象の検証完了 BattleId:{BattleId} Count:{Count}")]
    public static partial void GroupRestoreValidated(
        this ILogger logger,
        int battleId,
        int count
    );

    /// <summary>
    /// 復元用の更新SQLごとに、復元先の状態と更新件数を記録する。
    /// </summary>
    /// <param name="logger">出力先のロガー</param>
    /// <param name="battleId">対象の戦闘ID</param>
    /// <param name="status">復元先の状態（0：未行動、1：行動中、2：行動済）</param>
    /// <param name="affectedRows">今回のバッチで更新した件数</param>
    [LoggerMessage(
        EventId = 4024,
        Level = LogLevel.Debug,
        Message = "行動状態の復元SQL完了 BattleId:{BattleId} Status:{Status} AffectedRows:{AffectedRows}")]
    public static partial void GroupRestoreBatchFinished(
        this ILogger logger,
        int battleId,
        byte status,
        int affectedRows
    );

    /// <summary>
    /// 更新件数の検証後、コミット前に操作単位の合計更新件数を記録する。
    /// </summary>
    /// <param name="logger">出力先のロガー</param>
    /// <param name="operation">更新メソッド名</param>
    /// <param name="targetId">TransitStatusではグループID、SetStatuses・ResetStatusesでは戦闘ID</param>
    /// <param name="affectedRows">操作全体の更新件数</param>
    [LoggerMessage(
        EventId = 4025,
        Level = LogLevel.Debug,
        Message = "グループ更新完了 Operation:{Operation} TargetId:{TargetId} AffectedRows:{AffectedRows}")]
    public static partial void GroupUpdateFinished(
        this ILogger logger,
        string operation,
        int targetId,
        int affectedRows
    );

    /// <summary>
    /// トランザクション未開始で更新を拒否する際に、操作名と対象IDを記録する。
    /// </summary>
    /// <param name="logger">出力先のロガー</param>
    /// <param name="operation">更新メソッド名</param>
    /// <param name="targetId">TransitStatusではグループID、SetStatuses・ResetStatusesでは戦闘ID</param>
    [LoggerMessage(
        EventId = 4026,
        Level = LogLevel.Error,
        Message = "グループ更新トランザクションなし Operation:{Operation} TargetId:{TargetId}")]
    public static partial void GroupTransactionMissing(
        this ILogger logger,
        string operation,
        int targetId
    );

    /// <summary>
    /// 更新件数が一致せず例外を送出する直前に、期待件数と実際の更新件数を記録する。
    /// </summary>
    /// <param name="logger">出力先のロガー</param>
    /// <param name="operation">更新メソッド名</param>
    /// <param name="targetId">TransitStatusではグループID、SetStatuses・ResetStatusesでは戦闘ID</param>
    /// <param name="expectedRows">今回のSQLで更新する予定の件数</param>
    /// <param name="affectedRows">今回のSQLで実際に更新した件数</param>
    [LoggerMessage(
        EventId = 4027,
        Level = LogLevel.Error,
        Message = "グループ更新件数不正 Operation:{Operation} TargetId:{TargetId} ExpectedRows:{ExpectedRows} AffectedRows:{AffectedRows}")]
    public static partial void GroupUnexpectedRows(
        this ILogger logger,
        string operation,
        int targetId,
        int expectedRows,
        int affectedRows
    );

    /// <summary>
    /// 所属グループと復元対象のID集合が異なる場合に、双方の件数を記録する。
    /// </summary>
    /// <param name="logger">出力先のロガー</param>
    /// <param name="battleId">対象の戦闘ID</param>
    /// <param name="expectedCount">DB上で戦闘に所属するグループ数</param>
    /// <param name="suppliedCount">復元用辞書のキー数</param>
    [LoggerMessage(
        EventId = 4028,
        Level = LogLevel.Error,
        Message = "復元対象グループIDの集合が不一致 BattleId:{BattleId} ExpectedCount:{ExpectedCount} SuppliedCount:{SuppliedCount}")]
    public static partial void GroupRestoreInvalidIds(
        this ILogger logger,
        int battleId,
        int expectedCount,
        int suppliedCount
    );

    /// <summary>
    /// 未定義の状態または複数の行動中グループを検出した戦闘IDを記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4029,
        Level = LogLevel.Error,
        Message = "復元先の状態値が不正または行動中のグループが複数 BattleId:{BattleId}")]
    public static partial void GroupRestoreInvalidStatus(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// キャラクタ効果付与の開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4037,
        Level = LogLevel.Debug,
        Message = "効果付与開始 CasterId:{CasterId} TargetCount:{TargetCount}")]
    public static partial void EffectAddStarted(this ILogger logger, int casterId, int targetCount);

    /// <summary>
    /// 効果更新の開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4038,
        Level = LogLevel.Debug,
        Message = "効果操作開始 Operation:{Operation} TargetId:{TargetId}")]
    public static partial void EffectOperationStarted(this ILogger logger, string operation, int targetId);

    /// <summary>
    /// 効果更新SQLの完了を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4039,
        Level = LogLevel.Debug,
        Message = "効果更新SQL完了 Operation:{Operation} AffectedRows:{AffectedRows}")]
    public static partial void EffectOperationFinished(this ILogger logger, string operation, int affectedRows);

    /// <summary>
    /// トランザクション未開始による例外送出直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4040,
        Level = LogLevel.Error,
        Message = "効果更新トランザクションなし Operation:{Operation}")]
    public static partial void EffectTransactionMissing(this ILogger logger, string operation);

    /// <summary>
    /// 効果の失効削除と残りターン数の更新件数を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4041,
        Level = LogLevel.Debug,
        Message = "効果ターン更新SQL完了 GroupId:{GroupId} DeletedRows:{DeletedRows} UpdatedRows:{UpdatedRows}")]
    public static partial void EffectTurnsUpdated(this ILogger logger, int groupId, int deletedRows, int updatedRows);

    /// <summary>
    /// フィールド効果操作の開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4042,
        Level = LogLevel.Debug,
        Message = "フィールド効果操作開始 Operation:{Operation} TargetId:{TargetId}")]
    public static partial void FieldEffectOperationStarted(this ILogger logger, string operation, int targetId);

    /// <summary>
    /// フィールド効果更新の完了を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4043,
        Level = LogLevel.Debug,
        Message = "フィールド効果更新SQL完了 Operation:{Operation} AffectedRows:{AffectedRows}")]
    public static partial void FieldEffectOperationFinished(this ILogger logger, string operation, int affectedRows);

    /// <summary>
    /// トランザクション未開始による例外送出直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4044,
        Level = LogLevel.Error,
        Message = "フィールド効果更新トランザクションなし Operation:{Operation}")]
    public static partial void FieldEffectTransactionMissing(this ILogger logger, string operation);

    /// <summary>
    /// フィールド効果の失効削除と残りターン数の更新件数を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4045,
        Level = LogLevel.Debug,
        Message = "フィールド効果ターン更新SQL完了 GroupId:{GroupId} DeletedRows:{DeletedRows} UpdatedRows:{UpdatedRows}")]
    public static partial void FieldEffectTurnsUpdated(this ILogger logger, int groupId, int deletedRows, int updatedRows);

    /// <summary>
    /// REVISION取得開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4046,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-GetRevision 開始 BattleId:{BattleId}")]
    public static partial void RepositoryGetRevisionStarted(this ILogger logger, int battleId);

    /// <summary>
    /// REVISION取得結果を記録する。nullは戦闘不存在を表す。
    /// </summary>
    [LoggerMessage(
        EventId = 4047,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-GetRevision 完了 BattleId:{BattleId} Revision:{Revision}")]
    public static partial void RepositoryGetRevisionFinished(this ILogger logger, int battleId, int? revision);

    /// <summary>
    /// 戦闘状態取得開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4048,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得開始 BattleId:{BattleId}")]
    public static partial void RepositoryGetBattleStateStarted(this ILogger logger, int battleId);

    /// <summary>
    /// 戦闘状態取得完了と各配列の件数を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4049,
        Level = LogLevel.Debug,
        Message = "戦闘状態取得完了 BattleId:{BattleId} Revision:{Revision} GroupCount:{GroupCount} CharacterCount:{CharacterCount} EffectCount:{EffectCount} FieldEffectCount:{FieldEffectCount}")]
    public static partial void RepositoryGetBattleStateFinished(
        this ILogger logger, int battleId, int revision, int groupCount,
        int characterCount, int effectCount, int fieldEffectCount);

    /// <summary>
    /// 存在確認済みの戦闘が取得できない場合の例外送出直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4050,
        Level = LogLevel.Error,
        Message = "存在確認済みの戦闘状態を取得できませんでした。 BattleId:{BattleId}")]
    public static partial void RepositoryBattleStateMissing(this ILogger logger, int battleId);

    /// <summary>
    /// トランザクション未開始による例外送出直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4051,
        Level = LogLevel.Error,
        Message = "戦闘状態取得トランザクションなし BattleId:{BattleId}")]
    public static partial void RepositoryBattleStateTransactionMissing(this ILogger logger, int battleId);

    #endregion

    #region DBトランザクション管理

    /// <summary>
    /// 開始・確定・取消の呼び出しを記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4030,
        Level = LogLevel.Debug,
        Message = "DBトランザクション操作開始 Operation:{Operation}")]
    public static partial void TransactionOperationStarted(
        this ILogger logger,
        string operation
    );

    /// <summary>
    /// 確定・取消を実行する直前に対象を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4031,
        Level = LogLevel.Debug,
        Message = "DBトランザクション操作対象 Operation:{Operation} TransactionId:{TransactionId}")]
    public static partial void TransactionCompleting(
        this ILogger logger,
        string operation,
        Guid transactionId
    );

    /// <summary>
    /// DB操作と必要な後処理が完了した時点で記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4032,
        Level = LogLevel.Debug,
        Message = "DBトランザクション操作完了 Operation:{Operation} TransactionId:{TransactionId}")]
    public static partial void TransactionOperationFinished(
        this ILogger logger,
        string operation,
        Guid transactionId
    );

    /// <summary>
    /// スコープ終了時に残っていたトランザクションの破棄開始を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4033,
        Level = LogLevel.Debug,
        Message = "未破棄のDBトランザクションを破棄開始 TransactionId:{TransactionId}")]
    public static partial void TransactionScopeCleanup(
        this ILogger logger,
        Guid transactionId
    );

    /// <summary>
    /// 二重開始の例外送出直前に記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 4034,
        Level = LogLevel.Error,
        Message = "DBトランザクションが既に存在します。")]
    public static partial void TransactionAlreadyActive(
        this ILogger logger
    );

    /// <summary>
    /// 開始されていないトランザクションの確定・取消を拒否する。
    /// </summary>
    [LoggerMessage(
        EventId = 4035,
        Level = LogLevel.Error,
        Message = "操作対象のDBトランザクションがありません。 Operation:{Operation}")]
    public static partial void TransactionNotActive(
        this ILogger logger,
        string operation
    );

    /// <summary>
    /// 破棄済みの管理クラスに対する操作を拒否する。
    /// </summary>
    [LoggerMessage(
        EventId = 4036,
        Level = LogLevel.Error,
        Message = "破棄済みのTransactionManagerが呼び出されました。 Operation:{Operation}")]
    public static partial void TransactionManagerDisposed(
        this ILogger logger,
        string operation
    );

    #endregion

    #region 共通例外・システム障害関連

    /// <summary>
    /// 共通例外ハンドラで未処理例外の詳細を記録する。
    /// </summary>
    [LoggerMessage(
        EventId = 9001,
        Level = LogLevel.Error,
        Message = "サーバーエラー")]
    public static partial void InternalServerError(
        this ILogger logger,
        Exception exception
    );

    #endregion
}
=======
    private static readonly Dictionary<int, LogDefinition> Definitions = new()
    {
        // HTTP・Middleware
        { 1001, new(LogLevel.Information, "リクエスト開始 Method:{Method} Path:{Path}") },
        { 1002, new(LogLevel.Information, "リクエスト終了 StatusCode:{StatusCode} ElapsedMs:{ElapsedMs}") },
        { 1003, new(LogLevel.Debug, "リクエスト不良 Action:{Action}") },
        { 1004, new(LogLevel.Information, "リクエスト中断 StatusCode:{StatusCode} HasStarted:{HasStarted} ElapsedMs:{ElapsedMs}") },
        { 1005, new(LogLevel.Error, "リクエスト異常終了 StatusCode:{StatusCode} HasStarted:{HasStarted} ElapsedMs:{ElapsedMs}") },
        { 1006, new(LogLevel.Error, "応答生成時にリクエストIDを取得できませんでした。") },

        // Controller
        { 2001, new(LogLevel.Debug, "動画情報取得API Controller-Resolve開始 MovieId:{MovieId}") },
        { 2002, new(LogLevel.Debug, "動画情報取得API Controller-Resolve 動画IDが空") },
        { 2003, new(LogLevel.Debug, "動画情報取得API Controller-Resolve 動画ID検証完了") },
        { 2004, new(LogLevel.Debug, "動画情報取得API Controller-Resolve 動画が存在しない") },
        { 2005, new(LogLevel.Debug, "動画情報取得API Controller-Resolve完了") },
        { 2006, new(LogLevel.Debug, "動画配信API Controller-Foobar開始") },
        { 2007, new(LogLevel.Debug, "動画配信API Controller-Foobar完了") },

        // Service
        { 3001, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 開始 Id:{MovieId}") },
        { 3002, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 配信先URL生成開始 Id:{MovieId}") },
        { 3003, new(LogLevel.Error, "動画配信先URL生成失敗 MovieId:{MovieId}") },
        { 3004, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 完了") },
        { 3005, new(LogLevel.Debug, "動画情報取得API Service-ResolveMovieInfoAsync 動画なし MovieId:{MovieId}") },

        // Repository・DB
        { 4001, new(LogLevel.Debug, "動画情報取得API Repository-GetMovieFromId 開始 id:{MovieId}") },
        { 4002, new(LogLevel.Debug, "動画情報取得API Repository-GetMovieFromId 完了 MovieId:{MovieId} Found:{IsFound}") },
        { 4003, new(LogLevel.Error, "DB接続文字列が未設定です。設定名:{ConnectionName}") },
        { 4004, new(LogLevel.Debug, "戦闘情報 Repository-GetFromId 開始 BattleId:{BattleId}") },
        { 4005, new(LogLevel.Debug, "戦闘情報 Repository-GetFromId 完了 BattleId:{BattleId} Found:{IsFound}") },
        { 4006, new(LogLevel.Debug, "戦闘情報 Repository-IncrementRound 開始 BattleId:{BattleId}") },
        { 4007, new(LogLevel.Debug, "戦闘情報 Repository-IncrementRevision 開始 BattleId:{BattleId}") },
        { 4008, new(LogLevel.Debug, "戦闘情報 Repository-SetRound 開始 BattleId:{BattleId} Round:{Round}") },
        { 4009, new(LogLevel.Debug, "戦闘情報 Repository-{Operation} 更新SQL完了 BattleId:{BattleId} AffectedRows:{AffectedRows}") },
        { 4010, new(LogLevel.Error, "戦闘情報 Repository-{Operation} トランザクションなし BattleId:{BattleId}") },
        { 4011, new(LogLevel.Error, "戦闘情報 Repository-{Operation} 更新件数不正 BattleId:{BattleId} AffectedRows:{AffectedRows}") },
        { 4012, new(LogLevel.Debug, "キャラクタ取得開始 CharacterId:{CharacterId}") },
        { 4013, new(LogLevel.Debug, "キャラクタ取得完了 CharacterId:{CharacterId} Found:{Found}") },
        { 4014, new(LogLevel.Debug, "グループ所属キャラクタ一覧取得開始 GroupId:{GroupId}") },
        { 4015, new(LogLevel.Debug, "グループ所属キャラクタ一覧取得完了 GroupId:{GroupId} Count:{Count}") },
        { 4016, new(LogLevel.Debug, "グループ取得開始 GroupId:{GroupId}") },
        { 4017, new(LogLevel.Debug, "グループ取得完了 GroupId:{GroupId} Found:{Found}") },
        { 4018, new(LogLevel.Debug, "戦闘所属グループ一覧取得開始 BattleId:{BattleId}") },
        { 4019, new(LogLevel.Debug, "戦闘所属グループ一覧取得完了 BattleId:{BattleId} Count:{Count}") },
        { 4020, new(LogLevel.Debug, "行動状態遷移開始 GroupId:{GroupId}") },
        { 4021, new(LogLevel.Debug, "行動状態復元開始 BattleId:{BattleId}") },
        { 4022, new(LogLevel.Debug, "行動状態初期化開始 BattleId:{BattleId}") },
        { 4023, new(LogLevel.Debug, "復元対象の検証完了 BattleId:{BattleId} Count:{Count}") },
        { 4024, new(LogLevel.Debug, "行動状態の復元SQL完了 BattleId:{BattleId} Status:{Status} AffectedRows:{AffectedRows}") },
        { 4025, new(LogLevel.Debug, "グループ更新完了 Operation:{Operation} TargetId:{TargetId} AffectedRows:{AffectedRows}") },
        { 4026, new(LogLevel.Error, "グループ更新トランザクションなし Operation:{Operation} TargetId:{TargetId}") },
        { 4027, new(LogLevel.Error, "グループ更新件数不正 Operation:{Operation} TargetId:{TargetId} ExpectedRows:{ExpectedRows} AffectedRows:{AffectedRows}") },
        { 4028, new(LogLevel.Error, "復元対象グループIDの集合が不一致 BattleId:{BattleId} ExpectedCount:{ExpectedCount} SuppliedCount:{SuppliedCount}") },
        { 4029, new(LogLevel.Error, "復元先の状態値が不正または行動中のグループが複数 BattleId:{BattleId}") },

        // DBトランザクション管理
        { 4030, new(LogLevel.Debug, "DBトランザクション操作開始 Operation:{Operation}") },
        { 4031, new(LogLevel.Debug, "DBトランザクション操作対象 Operation:{Operation} TransactionId:{TransactionId}") },
        { 4032, new(LogLevel.Debug, "DBトランザクション操作完了 Operation:{Operation} TransactionId:{TransactionId}") },
        { 4033, new(LogLevel.Debug, "未破棄のDBトランザクションを破棄開始 TransactionId:{TransactionId}") },
        { 4034, new(LogLevel.Error, "DBトランザクションが既に存在します。") },
        { 4035, new(LogLevel.Error, "操作対象のDBトランザクションがありません。 Operation:{Operation}") },
        { 4036, new(LogLevel.Error, "破棄済みのTransactionManagerが呼び出されました。 Operation:{Operation}") },

        // 効果・フィールド効果
        { 4037, new(LogLevel.Debug, "効果付与開始 CasterId:{CasterId} TargetCount:{TargetCount}") },
        { 4038, new(LogLevel.Debug, "効果操作開始 Operation:{Operation} TargetId:{TargetId}") },
        { 4039, new(LogLevel.Debug, "効果更新SQL完了 Operation:{Operation} AffectedRows:{AffectedRows}") },
        { 4040, new(LogLevel.Error, "効果更新トランザクションなし Operation:{Operation}") },
        { 4041, new(LogLevel.Debug, "効果ターン更新SQL完了 GroupId:{GroupId} DeletedRows:{DeletedRows} UpdatedRows:{UpdatedRows}") },
        { 4042, new(LogLevel.Debug, "フィールド効果操作開始 Operation:{Operation} TargetId:{TargetId}") },
        { 4043, new(LogLevel.Debug, "フィールド効果更新SQL完了 Operation:{Operation} AffectedRows:{AffectedRows}") },
        { 4044, new(LogLevel.Error, "フィールド効果更新トランザクションなし Operation:{Operation}") },
        { 4045, new(LogLevel.Debug, "フィールド効果ターン更新SQL完了 GroupId:{GroupId} DeletedRows:{DeletedRows} UpdatedRows:{UpdatedRows}") },

        // 共通例外・システム障害
        { 9001, new(LogLevel.Error, "サーバーエラー") },
    };

    internal static LogDefinition? Find(int eventId) => Definitions.GetValueOrDefault(eventId);
}
>>>>>>> infrastructure/v1.2.0/logging
