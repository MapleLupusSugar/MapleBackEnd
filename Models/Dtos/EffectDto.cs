namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 複数のキャラクタへの効果付与・上書きに必要な情報を保持するDTO。
/// </summary>
public record EffectDto
{
    /// <summary>
    /// 術者キャラクタID。
    /// </summary>
    public required int CasterId {get; init;}

    /// <summary>
    /// 効果付与対象のキャラクタID一覧。
    /// </summary>
    public required int[] TargetIds{get; init;}

    /// <summary>
    /// 効果名（1～100文字）。
    /// </summary>
    public required string Name {get; init;}

    /// <summary>
    /// 効果の残りターン数（1～999）。nullは永続効果を表す。
    /// </summary>
    public required int? RemainingTurns{get; init;}

    /// <summary>
    /// 効果の説明（最大1000文字）。nullは説明なしを表す。
    /// </summary>
    public string? Description{get; init;}
}
