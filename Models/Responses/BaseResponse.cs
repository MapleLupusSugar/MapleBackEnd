namespace MapleBackEnd.Models.Responses;

/// <summary>
/// 全レスポンスの基底クラス
/// </summary>
public abstract record BaseResponse
{
    /// <summary>
    /// ログとの紐づけ用ID
    /// </summary>
    public required string RequestId {get; init;}

    /// <summary>
    /// レスポンスのタイムスタンプ
    /// </summary>
    public DateTimeOffset TimeStamp {get; init;} = DateTimeOffset.UtcNow;

}