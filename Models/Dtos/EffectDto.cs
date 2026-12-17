namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 効果用Dto
/// </summary>
public record EffectDto
{
    public required int CasterId {get; init;}

    public required int[] TargetIds{get; init;}

    public required string Name {get; init;}

    public required int? RemainingTurns{get; init;}

    public string? Description{get; init;}
}