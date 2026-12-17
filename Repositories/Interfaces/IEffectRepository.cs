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
        /// </summary>
        /// <param name="effect">付与する効果DTO</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>更新件数</returns>
        Task<int> AddEffect(EffectDto effect,  CancellationToken cancellationToken);

        /// <summary>
        /// 術者に紐づく効果全ての残りラウンド数を-1する。
        /// </summary>
        /// <param name="casterId">術者のキャラクタID</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns></returns>
        Task SubtractRemainingByCaster(int casterId, CancellationToken cancellationToken);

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

        /// <summary>
        /// 残りラウンドが0である効果を削除する。
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task ClearEffectRemainingZero(CancellationToken cancellationToken);
    }
}
