using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;

namespace MapleBackEnd.Services;

/// <summary>
/// 戦闘のラウンド進行・Undo・Redoの業務処理を担当するサービスインターフェース。
/// </summary>
public interface IBattleService
{
    Task<(BattleStateResultKind, BattleResponseData?)> GetBattleData(int battleId, GetBattleRequest requestQuery, CancellationToken cancellationToken);
}
