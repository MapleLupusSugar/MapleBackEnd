namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 戦闘状態一括取得の内部用DTO。
/// </summary>
public record BattleStateDto
{
    /// <summary>
    /// 戦闘ID。
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// 現在のラウンド数。
    /// </summary>
    public required int Round { get; init; }

    /// <summary>
    /// 現在の戦闘状態のREVISION。
    /// </summary>
    public required int Revision { get; init; }

    /// <summary>
    /// 所属する全キャラクタグループ。
    /// </summary>
    public required GroupDto[] Groups { get; init; }

    /// <summary>
    /// 所属する全キャラクタ。
    /// </summary>
    public required CharacterDto[] Characters { get; init; }

    /// <summary>
    /// 有効なキャラクタ効果。
    /// </summary>
    public required EffectStateDto[] Effects { get; init; }

    /// <summary>
    /// 有効なフィールド効果。
    /// </summary>
    public required FieldEffectStateDto[] FieldEffects { get; init; }
}
