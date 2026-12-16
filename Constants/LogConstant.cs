using Microsoft.Extensions.Logging;

namespace MapleBackEnd.Constants;

/// <summary>
/// ログ定義クラス
/// </summary>
public static partial class LogConstant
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
    /// <param name="statusCode">リクエストHTTPメソッド</param>
    /// <param name="elapsedMs">APIエンドポイント</param>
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
    /// リクエストが悪いよ
    /// </summary>
    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Debug,
        Message = "リクエスト不良 Action:{Action}")]
    public static partial void RequestInvalid(
        this ILogger logger,
        string? action
    );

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
    /// 動画情報取得API Controller-動画存在しない
    /// </summary>
    [LoggerMessage(
        EventId = 2005,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Controller-Resolve完了")]
    public static partial void ControllerResolveFinished(
        this ILogger logger
    );

    [LoggerMessage(
        EventId = 2006,
        Level = LogLevel.Debug,
        Message = "動画配信API Controller-Foobar開始")]
    public static partial void ControllerStreamStarted(this ILogger logger);

    [LoggerMessage(
        EventId = 2007,
        Level = LogLevel.Debug,
        Message = "動画配信API Controller-Foobar完了")]
    public static partial void ControllerStreamFinished(this ILogger logger);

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

    [LoggerMessage(
        EventId = 3005,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Service-ResolveMovieInfoAsync 動画なし MovieId:{MovieId}")]
    public static partial void ServiceResolveNoMovie(this ILogger logger, Guid movieId);

    #endregion

    #region Repository・DB関連

    [LoggerMessage(
        EventId = 4001,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Repository-GetMovieFromId 開始 id:{MovieId}")]
    public static partial void RepositoryGetMovieFromIdStarted(
        this ILogger logger,
        Guid movieId
    );

    [LoggerMessage(
        EventId = 4002,
        Level = LogLevel.Debug,
        Message = "動画情報取得API Repository-GetMovieFromId 完了 MovieId:{MovieId} Found:{IsFound}")]
    public static partial void RepositoryGetMovieFromIdFinished(
        this ILogger logger,
        Guid movieId,
        bool isFound
    );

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
        Message = "戦闘情報 Repository-AddRound 開始 BattleId:{BattleId}")]
    public static partial void RepositoryAddRoundStarted(
        this ILogger logger,
        int battleId
    );

    /// <summary>
    /// REVISION加算開始
    /// </summary>
    [LoggerMessage(
        EventId = 4007,
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-AddRevision 開始 BattleId:{BattleId}")]
    public static partial void RepositoryAddRevisionStarted(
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
        Level = LogLevel.Debug,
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
        Level = LogLevel.Debug,
        Message = "戦闘情報 Repository-{Operation} 更新件数不正 BattleId:{BattleId} AffectedRows:{AffectedRows}")]
    public static partial void RepositoryBattleUnexpectedRows(
        this ILogger logger,
        string operation,
        int battleId,
        int affectedRows
    );

    #endregion

    #region 共通例外・システム障害関連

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