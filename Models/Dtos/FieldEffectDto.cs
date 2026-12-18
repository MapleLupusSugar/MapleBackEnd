namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// フィールド効果用Dto
/// </summary>
public record FieldEffectDto
{
    public required int CasterId { get; init; }

    public required string Name { get; init; }

    public required int? RemainingTurns { get; init; }

    public required int CenterX { get; init; }

    public required int CenterY { get; init; }

    public required int Radius { get; init; }

    public string? Description { get; init; }
}