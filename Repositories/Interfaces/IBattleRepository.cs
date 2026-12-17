namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// ラウンドおよびREVISIONの操作を担当するリポジトリインターフェース
    /// </summary>
    public interface IBattleRepository
    {
        /// <summary>
        /// 指定した戦闘のラウンド数を1加算する。
        /// </summary>
        Task<bool> IncrementRound(
            int battleId,
            CancellationToken cancellationToken);

        /// <summary>
        /// 指定したREVISIONと現在のREVISIONが一致する場合、
        /// REVISIONを1加算する。
        /// </summary>
        Task<bool> IncrementRevision(
            int battleId,
            int expectedRevision,
            CancellationToken cancellationToken);
    }
}
