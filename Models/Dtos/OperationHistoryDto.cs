namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 操作履歴の登録用明細DTO。
/// </summary>
public record OperationHistoryDto
{
    /// <summary>
    /// 戦闘ID。
    /// </summary>
    public required int BattleId { get; init; }

    /// <summary>
    /// 操作概要。
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// 操作前Json
    /// </summary>
    public required string BeforeSnapshot { get; init; }

    /// <summary>
    ///　操作後Json
    /// </summary>
    public required string AfterSnapshot { get; init; }
}
