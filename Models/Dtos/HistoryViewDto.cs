namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 閲覧用の履歴DTO
/// </summary>
public record HistoryViewDto
{
    /// <summary>
    /// 操作概要。
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// UNDOされたか否か。
    /// </summary>
    public required bool IsUndone { get; init; }

}