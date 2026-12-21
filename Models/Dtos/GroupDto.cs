namespace MapleBackEnd.Models.Dtos;

/// <summary>
/// 戦闘状態に含まれるキャラクタグループ情報を保持するDTO。
/// </summary>
public record GroupDto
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
    /// 行動状態（0：未行動、1：行動中、2：行動済）。
    /// </summary>
    public required byte Status { get; init; }
}
