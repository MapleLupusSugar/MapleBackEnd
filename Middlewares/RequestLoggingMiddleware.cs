using System.Diagnostics;
using MapleBackEnd.Constants;
using Microsoft.AspNetCore.Routing;
using Serilog.Context;
using MapleBackEnd.Utils;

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
        public async Task InvokeAsync(HttpContext context, ErrorEmailNotifier notifier)
        {
            using var notificationScope = notifier.Begin(context.TraceIdentifier);

            //時間計測開始
            var stopwatch = Stopwatch.StartNew();

            // 選択されたルートからAPI識別子を取得し、リクエスト全体のログに付与する。
            var routeName = context.GetEndpoint()?.Metadata.GetMetadata<IRouteNameMetadata>()?.RouteName;
            using var apiIdScope = LogContext.PushProperty("ApiId", ConstantValues.ApiId.FromRouteName(routeName));

            //開始ログ
            _logger.WriteLog(1001, context.Request.Method, context.Request.Path.ToString());

            try
            {
                //リクエストに対する処理
                await next(context);


            }
            //中断に関連する例外が伝搬した場合
            catch (Exception exception)
                when (context.RequestAborted.IsCancellationRequested
                        && exception is OperationCanceledException or IOException)
            {
                _logger.WriteLog(1004, context.Response.StatusCode, context.Response.HasStarted, stopwatch.ElapsedMilliseconds);
            }
            catch
            {
                //標準例外処理Middlewareで処理できなかった場合
                _logger.WriteLog(1005, context.Response.StatusCode, context.Response.HasStarted, stopwatch.ElapsedMilliseconds);
                throw;
            }
            // 例外のない中断、または標準Middlewareで処理済みの中断
            if (context.RequestAborted.IsCancellationRequested)
            {
                _logger.WriteLog(1004, context.Response.StatusCode, context.Response.HasStarted, stopwatch.ElapsedMilliseconds);
                return;
            }

            //通常終了　中断なし
            _logger.WriteLog(1002, context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
