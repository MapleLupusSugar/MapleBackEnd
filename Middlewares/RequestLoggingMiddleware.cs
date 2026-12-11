using System.Diagnostics;

namespace MapleBackEnd.Middlewares
{
    /// <summary>
    /// HTTPリクエストログのためのミドルウェアクラス
    /// </summary>
    public sealed class RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger
    )
    {
        /// <summary>
        /// ロガー
        /// </summary>
        private readonly ILogger<RequestLoggingMiddleware> _logger = logger;

        /// <summary>
        /// 起動
        /// </summary>
        /// <param name="context">HTTPコンテキスト</param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context)
        {
            // ログの共通情報を設定
            using var scope = logger.BeginScope(
                new Dictionary<string, object>
                {
                    ["TraceId"] = context.TraceIdentifier
                });

            //時間計測開始
            var stopwatch = Stopwatch.StartNew();

            //開始ログ
            _logger.LogInformation("リクエスト開始 Method:{Method} Path:{Path}",
                                    context.Request.Method,
                                    context.Request.Path);

            try
            {
                //実処理
                await next(context);

                //終了ログ
                _logger.LogInformation(
                    "リクエスト終了 StatusCode:{StatusCode} " +
                    "ElapsedMs:{ElapsedMs}",
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds);
            }
            //中断の場合
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation(
                    "リクエスト中断");

                throw;
            }
        }
    }
}