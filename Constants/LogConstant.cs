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

    #endregion
}