namespace MapleBackEnd.Models.Responses;

/// <summary>
/// 戦闘状態に含まれるキャラクタ効果情報。
/// </summary>
public record EffectResponseData
{
    /// <summary>
    /// レコードID。
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// 術者キャラクタID。
    /// </summary>
    public required int CasterId { get; init; }

    /// <summary>
    /// 効果対象キャラクタID。
    /// </summary>
    public required int TargetId { get; init; }

    /// <summary>
    /// 効果名（1～100文字、空白のみ不可）。
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// 残りターン数（1～999）。nullは永続効果を表す。
    /// </summary>
    public required int? RemainingTurns { get; init; }

    /// <summary>
    /// 効果の説明（最大1000文字）。nullは説明なし。
    /// </summary>
    public required string? Description { get; init; }
}
