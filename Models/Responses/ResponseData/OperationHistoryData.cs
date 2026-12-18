namespace MapleBackEnd.Models.Responses;

/// <summary>
/// 操作履歴の閲覧用明細データ（暫定）。復元用スナップショットは含めない。
/// </summary>
public record OperationHistoryData
{
    /// <summary>
    /// レコードID。
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// 操作概要。
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// 操作記録の作成日時（UTC）。
    /// </summary>
    public required DateTime CreatedAt { get; init; }

    /// <summary>
    /// 取り消し済みかどうか。
    /// </summary>
    public required bool IsUndone { get; init; }
}
