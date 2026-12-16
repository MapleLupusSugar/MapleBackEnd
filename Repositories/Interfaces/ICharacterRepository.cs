using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// Characterリポジトリインターフェース
    /// </summary>
    public interface ICharacterRepository
    {
        /// <summary>
        /// idから1件取得　ないならnull
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Character? GetFromId(int id);

        /// <summary>
        /// グループに属するキャラクタ群を取得する
        /// </summary>
        /// <param name="groupId">グループID</param>
        /// <returns></returns>
        public List<Character> GetFromGroupId(int groupId);
    }
}
