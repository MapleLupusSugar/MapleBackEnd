using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// CharacterGroupリポジトリインターフェース
    /// </summary>
    public interface ICharacterGroupRepository
    {
        /// <summary>
        /// idから1件取得　ないならnull
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public CharacterGroup? GetFromId(int id);

        /// <summary>
        /// 戦闘に属するキャラクタグループ群を取得
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <returns></returns>
        public List<CharacterGroup> GetFromBattleId(int battleId);

        /// <summary>
        /// 行動状態を未行動->行動中->行動終了に従って1つ進める
        /// </summary>
        /// <param name="groupId">対象レコードのID</param>
        public void TransitStatus(int groupId);

        /// <summary>
        /// UNDO/REDO用
        /// 完全にテーブルを書き換える
        /// </summary>
        /// <param name="battleId">FKである戦闘ID</param>
        /// <param name="afterRecords">書き換え後レコードリスト</param>
        public void OverWrite(int battleId,List<CharacterGroup> afterRecords);
    }
}
