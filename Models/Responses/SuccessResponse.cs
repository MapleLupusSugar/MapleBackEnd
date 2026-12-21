namespace MapleBackEnd.Models.Responses
{
    /// <summary>
    /// API固有のデータを持たない成功レスポンス。
    /// </summary>
    public sealed record SuccessResponse : BaseResponse
    {
    }

    /// <summary>
    /// API固有のデータを持つ成功レスポンス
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