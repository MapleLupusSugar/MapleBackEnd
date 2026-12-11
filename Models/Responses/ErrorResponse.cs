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
        public required string ErrorCode {get; init;}

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        public required string ErrorMessage {get; init;}

    }
}