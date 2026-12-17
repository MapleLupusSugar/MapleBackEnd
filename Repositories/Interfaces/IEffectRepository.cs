using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 付与・剥奪および更新を担当するリポジトリインターフェース
    /// </summary>
    public interface IEffectRepository
    {
        /// <summary>
        /// 効果を付与する。
        /// 同対象に同名効果を付与する場合は上書きする。
        /// </summary>
        /// <param name="effect">付与する効果DTO</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>新規登録件数と上書き更新件数の合計</returns>
        Task<int> AddEffect(EffectDto effect, CancellationToken cancellationToken);

        /// <summary>
        /// 指定グループに所属するキャラクタが術者となっている
        /// 全効果の残りターン数を1減算する。
        /// 残りターン数が1の効果は削除する。
        /// 永続効果は変更しない。
        /// </summary>
        Task SubtractRemainingByGroup(
            int groupId,
            CancellationToken cancellationToken);

        /// <summary>
        /// 効果を剥奪する。
        /// </summary>
        /// <param name="effectId">効果ID</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>削除できたならtrue</returns>
        Task<bool> DeleteEffect(int effectId, CancellationToken cancellationToken);

        /// <summary>
        /// キャラクタにある効果を全て剥奪する。
        /// </summary>
        /// <param name="targetId">対象キャラクタID</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns></returns>
        Task ClearEffectByTarget(int targetId, CancellationToken cancellationToken);

    }
}
