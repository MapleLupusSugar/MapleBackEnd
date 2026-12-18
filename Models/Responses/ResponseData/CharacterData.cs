namespace MapleBackEnd.Models.Responses;

/// <summary>
/// 戦闘状態に含まれるキャラクタ情報。
/// </summary>
public record CharacterData
{
    /// <summary>
    /// レコードID。
    /// </summary>
    public required int Id { get; init; }

    /// <summary>
    /// 名称。
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// 所属グループID。
    /// </summary>
    public required int GroupId { get; init; }
}
