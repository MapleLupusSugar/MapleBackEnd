using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 戦闘全体の状態取得およびスナップショットからの復元を担当するリポジトリインターフェース
    /// </summary>
    public interface IBattleStateRepository
    { 
        Task<BattleStateDto> GetBattleState(int battleId, CancellationToken cancellationToken);

        Task RestoreFromSnapShot();
    }
}
