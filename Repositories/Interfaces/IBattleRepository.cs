using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// Battleリポジトリインターフェース
    /// </summary>
    public interface IBattleRepository
    {
        /// <summary>
        /// IDから戦闘テーブルのレコード1件を返す
        /// 無い場合はnull
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Battle? GetFromId(int id);

        /// <summary>
        /// レコードのラウンドを+1する
        /// (Revisionも+1しておくこと)
        /// </summary>
        /// <param name="id">対象レコードのID</param>
        public void AddRound(int id);

        /// <summary>
        /// レコードのリビジョン+1
        /// </summary>
        /// <param name="id">対象レコードのID</param>
        public void AddRevision(int id);

        /// <summary>
        /// UNDO/REDO用
        /// あるレコードを完全に書き換える
        /// </summary>
        /// <param name="afterRecord">
        /// 書き換え先レコード(ここからID取得)
        /// </param>
        public void OverWrite(Battle afterRecord);
    }
}
