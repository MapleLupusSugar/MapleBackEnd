using MapleAppInfra.Logging;
using MapleBackEnd.Constants;
using MapleBackEnd.Utils;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Models.Responses
{
    /// <summary>
    /// レスポンスFactoryクラス
    /// </summary>
    public sealed class ResponseFactory(
        IHttpContextAccessor httpContextAccessor,
        IMapleLogger<ResponseFactory> logger
    ) : IResponseFactory
    {
        /// <summary>
        /// HTTPコンテキストアクセサ
        /// </summary>
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IMapleLogger<ResponseFactory> _logger = logger;

        /// <summary>
        ///リクエストID取得
        /// </summary>
        private string GetRequestId()
        {
            var requestId = _httpContextAccessor.HttpContext?.TraceIdentifier;
            if (requestId is null)
            {
                _logger.WriteLog(1006);
                throw new InvalidOperationException(ExceptionMessage.HTTP_CONTEXT_NONE);
            }

            return requestId;
        }

        /// <summary>
        /// API固有のデータを持たない成功レスポンスを作成する。
        /// </summary>
        /// <returns>成功レスポンス</returns>
        public SuccessResponse CreateSuccess()
        {
            return new SuccessResponse()
            {
                RequestId = GetRequestId()
            };
        }

        /// <summary>
        /// 成功レスポンス作成
        /// </summary>
        /// <typeparam name="T">API固有レスポンスデータの型</typeparam>
        /// <param name="data">レスポンス内部データ</param>
        /// <returns></returns>
        public SuccessResponse<T> CreateSuccess<T>(T data)
        {
            return new SuccessResponse<T>()
            {
                RequestId = GetRequestId(),
                Data = data
            };
        }

        /// <summary>
        /// エラーレスポンス作成
        /// </summary>
        /// <param name="errorDefinition">エラー定義パターン</param>
        /// <returns></returns>
        public ErrorResponse CreateError(ErrorDefinition errorDefinition)
        {
            return new ErrorResponse()
            {
                RequestId = GetRequestId(),
                ErrorCode = errorDefinition.Code,
                ErrorMessage = errorDefinition.Message
            };
        }
    }
}