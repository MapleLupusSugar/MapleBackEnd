using System.ComponentModel.DataAnnotations;

namespace MapleBackEnd.Models.Requests;

/// <summary>
/// 戦闘状態一括取得リクエスト。
/// </summary>
public record GetBattleRequest : BaseRequest
{
    /// <summary>
    /// クライアントが保持する戦闘状態のREVISION（0以上）。
    /// 初回取得など、状態を保持していない場合は省略できる。
    /// </summary>
    [Range(0, int.MaxValue)]
    public int? Revision { get; init; }
}
