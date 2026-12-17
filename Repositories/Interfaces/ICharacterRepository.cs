using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// グループの行動状態の操作を担当するリポジトリインターフェース
    /// </summary>
    public interface ICharacterRepository
    {
        /// <summary>
        /// グループIDから、行動状態を遷移させる
        /// 未行動(STANDBY)->行動中(ACTIVE)
        /// 行動中(ACTIVE)->行動済(STANDBY)
        /// </summary>
        /// <param name="groupId">キャラクタグループID</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <return>更新したならtrue してない(ID不一致やDONEのとき)ならfalse</return>
        Task<bool> TransitStatus(int groupId, CancellationToken cancellationToken);

        /// <summary>
        /// 戦闘に属する全グループの行動状態を未行動(STANDBY)にする
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <param name="cancellationToken">キャンセルトークン</param>
        /// <returns></returns>
        Task InitStatus(int battleId, CancellationToken cancellationToken);


    }
}
