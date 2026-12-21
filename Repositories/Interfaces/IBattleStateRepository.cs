using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 戦闘全体の状態取得およびスナップショットからの復元を担当するリポジトリインターフェース
    /// </summary>
    public interface IBattleStateRepository
    { 
        /// <summary>
        /// 存在確認済みの戦闘について、現在の状態を一括取得する。
        /// 呼び出し元は同一トランザクション内で存在確認と取得を実行する。
        /// GETではSNAPSHOT分離レベル、更新中は戦闘単位の排他制御を使用する。
        /// </summary>
        /// <param name="battleId">対象の戦闘ID。</param>
        /// <param name="cancellationToken">キャンセルトークン。</param>
        /// <returns>指定戦闘の状態。</returns>
        /// <exception cref="InvalidOperationException">
        /// トランザクション未開始、または存在確認済みの戦闘が取得できない場合。
        /// </exception>
        Task<BattleStateDto> GetBattleState(int battleId, CancellationToken cancellationToken);

        Task RestoreFromSnapShot();
    }
}
