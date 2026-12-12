using System.Diagnostics;
using MapleBackEnd.Constants;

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
            // ログの共通情報RequestIdを設定
            // using var scope = _logger.BeginScope(
            //    "RequestId:{RequestId}", context.TraceIdentifier);

            //時間計測開始
            var stopwatch = Stopwatch.StartNew();

            //開始ログ
            _logger.RequestStarted(context.Request.Method, context.Request.Path);
                                    
            try
            {
                //実処理
                await next(context);

                //終了ログ
                _logger.RequestFinished(context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            }
            //中断の場合
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                _logger.RequestStop();

                throw;
            }
        }
    }
}