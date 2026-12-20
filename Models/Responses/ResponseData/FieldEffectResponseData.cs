namespace MapleBackEnd.Models.Responses;

/// <summary>
/// 戦闘状態に含まれるフィールド効果情報。
/// </summary>
public record FieldEffectResponseData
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
    /// 効果名（1～100文字、空白のみ不可）。
    /// </summary>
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
    public required int Radius { get; init; }

    /// <summary>
    /// 残りターン数（1～999）。nullは永続効果を表す。
    /// </summary>
    public required int? RemainingTurns { get; init; }

    /// <summary>
    /// 効果の説明（最大1000文字）。nullは説明なし。
    /// </summary>
    public required string? Description { get; init; }
}
