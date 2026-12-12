namespace MapleBackEnd.Models.Responses
{
    /// <summary>
    /// レスポンスFactoryクラス
    /// </summary>
    public sealed class ResponseFactory(
        IHttpContextAccessor httpContextAccessor
    )
    {
        /// <summary>
        /// HTTPコンテキストアクセサ
        /// </summary>
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        /// <summary>
        ///リクエストID取得
        /// </summary>
        private string GetRequestId()
        {
            return _httpContextAccessor.HttpContext?.TraceIdentifier
                ?? throw new InvalidOperationException("HttpContextを取得できませんでした。");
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
        /// <param name="errorCode">エラーコード</param>
        /// <param name="errorMessage">エラーメッセージ</param>
        /// <returns></returns>
        public ErrorResponse CreateError(string errorCode, string errorMessage)
        {
            return new ErrorResponse()
            {
                RequestId = GetRequestId(),
                ErrorCode = errorCode,
                ErrorMessage = errorMessage
            };
        }
    }
}