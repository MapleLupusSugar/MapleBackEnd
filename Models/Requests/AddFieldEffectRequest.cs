using System.ComponentModel.DataAnnotations;

namespace MapleBackEnd.Models.Requests;

/// <summary>
/// フィールド効果生成リクエスト。
/// </summary>
public record AddFieldEffectRequest : BaseTrpgRequest
{
    /// <summary>
    /// 術者キャラクタID。
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int CasterId { get; init; }

    /// <summary>
    /// 効果名（1～100文字、空白のみ不可）。
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    /// <summary>
    /// 中心点のX座標（m、負数・0を許容）。
    /// </summary>
    public required int CenterX { get; init; }

    /// <summary>
    /// 中心点のY座標（m、負数・0を許容）。
    /// </summary>
    public required int CenterY { get; init; }

    /// <summary>
    /// 半径（m、1以上）。
    /// </summary>
    [Range(1, int.MaxValue)]
    public required int Radius { get; init; }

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
