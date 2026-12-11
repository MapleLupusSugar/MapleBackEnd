using MapleBackEnd.Models.Responses;
using Microsoft.AspNetCore.Diagnostics;

namespace MapleBackEnd.Handlers
{
    /// <summary>
    /// 例外処理に対する共通ハンドラクラス
    /// </summary>
    public class GlobalExceptionHandler(
        ResponseFactory responseFactory,
        ILogger<GlobalExceptionHandler> logger
    ) : IExceptionHandler
    {

        //レスポンスファクトリ
        private readonly ResponseFactory _responseFactory = responseFactory;
        // ロガー
        private readonly ILogger<GlobalExceptionHandler> _logger = logger;

        /// <summary>
        /// 予期しない例外時共通レスポンス返却
        /// </summary>
        /// <param name="httpContext">HTTPコンテキスト</param>
        /// <param name="exception">例外情報</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>例外処理完了時true　処理しなければfalse</returns>
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            //ログ出力
            _logger.LogError(exception, "サーバ内部エラー TraceId:{TraceId}", httpContext.TraceIdentifier);

            //レスポンス生成
            var errResponse = new ErrorResponse()
            {
                TraceId = httpContext.TraceIdentifier,
                ErrorCode = "SERVER_ERROR",
                ErrorMessage = "サーバ内部でエラーが発生しました。"
            };

            //ステータスコード設定
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            //レスポンス返却
            await httpContext.Response.WriteAsJsonAsync(
                errResponse,
                cancellationToken : cancellationToken
            );

            //例外処理終了
            return true;
        }
    }
}