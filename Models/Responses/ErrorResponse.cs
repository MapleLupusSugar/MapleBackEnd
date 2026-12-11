namespace MapleBackEnd.Models.Responses
{
    /// <summary>
    /// 失敗レスポンスクラス
    /// </summary>
    public sealed record ErrorResponse : BaseResponse
    {
        /// <summary>
        /// エラーコード
        /// </summary>
        public string ErrorCode {get; init;}

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        public string ErrorMessage {get; init;}

        public ErrorResponse(string traceId, string errorCode, string errorMessage) : base(traceId)
        {
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }
    }
}