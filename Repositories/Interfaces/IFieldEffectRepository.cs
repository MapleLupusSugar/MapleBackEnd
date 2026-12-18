using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// フィールド効果の生成・削除および更新を担当するリポジトリインターフェース
    /// </summary>
    public interface IFieldEffectRepository
    {
        /// <summary>
        /// フィールド効果を生成する。
        /// </summary>
        /// <param name="fEffect">付与するフィールド効果DTO</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>追加できたならtrue</returns>
        Task<bool> AddFieldEffect(FieldEffectDto fEffect, CancellationToken cancellationToken);

        /// <summary>
        /// 指定グループに所属するキャラクタが術者となっている
        /// 全フィールド効果の残りターン数を1減算する。
        /// 残りターン数が1の効果は削除する。
        /// 永続効果は変更しない。
        /// </summary>
        Task SubtractRemainingByGroup(
            int groupId,
            CancellationToken cancellationToken);

        /// <summary>
        /// フィールド効果を剥奪する。
        /// </summary>
        /// <param name="fEffectId">フィールド効果ID</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns>削除できたならtrue</returns>
        Task<bool> DeleteFieldEffect(int fEffectId, CancellationToken cancellationToken);
    }
}
