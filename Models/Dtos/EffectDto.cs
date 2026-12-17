namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 効果用Dto
/// </summary>
public record EffectDto
{
    public required int CasterId {get; init;}

    public required int[] TargetId{get; init;}

    public required string Name {get; init;}

    public required int ReminingRounds{get; init;}

    public string? Description{get; init;}
}