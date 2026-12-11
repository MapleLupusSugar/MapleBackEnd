namespace MapleBackEnd.Models.Responses
{
    /// <summary>
    /// 成功レスポンス
    /// </summary>
    /// <typeparam name="T">各API固有のレスポンスデータ</typeparam>
    public sealed record SuccessResponse<T> : BaseResponse
    {
        /// <summary>
        /// API固有のデータ
        /// </summary>
        public required T Data {get; init;}

    }
}