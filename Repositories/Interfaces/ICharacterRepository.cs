using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// キャラクタの取得を行う。
    /// </summary>
    public interface ICharacterRepository
    {
        /// <summary>
        /// 指定したキャラクタを変更追跡なしで取得する。
        /// </summary>
        /// <param name="id">キャラクタID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>該当するキャラクタ。存在しない場合はnull。</returns>
        Task<Character?> GetFromId(int id, CancellationToken cancelToken);

        /// <summary>
        /// 指定したグループに所属する全キャラクタを変更追跡なしで取得する。
        /// </summary>
        /// <param name="groupId">グループID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>ID昇順の一覧。該当するレコードがなければ空のリスト。</returns>
        Task<List<Character>> GetFromGroupId(int groupId, CancellationToken cancelToken);
    }
}
