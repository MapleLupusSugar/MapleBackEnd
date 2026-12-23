using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Models.Validation;

namespace MapleBackEnd.Models.Requests;

/// <summary>
/// キャラクタ効果付与・上書きリクエスト。
/// </summary>
public record AddEffectRequest : BaseTrpgRequest
{
    /// <summary>
    /// 術者キャラクタID。
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int CasterId { get; init; }

    /// <summary>
    /// 対象キャラクタID一覧（1件以上、正の整数、重複不可）。
    /// </summary>
    [Required]
    [MinLength(1)]
    [DistinctElements]
    [PositiveElements]
    public required int[] TargetIds { get; init; }

    /// <summary>
    /// 効果名（1～100文字、空白のみ不可）。
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>
    /// 残りターン数（1～999）。明示的なnullは永続効果を表す。
    /// </summary>
    [Range(1, 999)]
    public required int? RemainingTurns { get; init; }

    /// <summary>
    /// 効果の説明（最大1000文字）。省略またはnullを許容する。
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; init; }
}
