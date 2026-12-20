namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 戦闘全体の状態取得およびスナップショットからの復元を担当するリポジトリクラス
    /// </summary>
    public sealed class BattleStateRepository : IBattleStateRepository
    {
        public Task GetBattleState()
        {
            throw new NotImplementedException();
        }

        public Task RestoreFromSnapShot()
        {
            throw new NotImplementedException();
        }
    }
}
