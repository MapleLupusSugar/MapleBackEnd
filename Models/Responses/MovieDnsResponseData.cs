namespace MapleBackEnd.Models.Responses;

/// <summary>
/// MovieDNSAPIのレスポンスデータクラス
/// </summary>
public record MovieDnsResponseData
{
    /// <summary>
    /// 動画名
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// 動画作成者名
    /// </summary>
    public required string Author { get; init; }

    /// <summary>
    /// 動画取得用URL
    /// </summary>
    public required string MovieUrl { get; init; }
}