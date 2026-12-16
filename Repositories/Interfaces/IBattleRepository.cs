using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// Battleリポジトリインターフェース
    /// 更新処理は呼び出し元が開始したDBトランザクション内で実行する。
    /// </summary>
    public interface IBattleRepository
    {
        /// <summary>
        /// IDに一致する戦闘レコードを1件取得する。変更追跡は行わない。
        /// </summary>
        /// <param name="id">戦闘ID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        /// <returns>戦闘レコード。存在しない場合はnull。</returns>
        Task<Battle?> GetFromId(int id, CancellationToken cancelToken);

        /// <summary>
        /// 指定した戦闘のラウンド数のみを1加算する。
        /// REVISIONは変更しない。
        /// </summary>
        /// <param name="id">戦闘ID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        Task AddRound(int id, CancellationToken cancelToken);

        /// <summary>
        /// 指定した戦闘のREVISIONのみを1加算する。
        /// REVISIONの一致検証と更新の直列化は呼び出し元が担当する。
        /// </summary>
        /// <param name="id">戦闘ID</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        Task AddRevision(int id, CancellationToken cancelToken);

        /// <summary>
        /// 指定した戦闘のラウンド数を指定値に更新する。
        /// Undo・Redoなどの復元処理に使用し、REVISIONは変更しない。
        /// </summary>
        /// <param name="id">戦闘ID</param>
        /// <param name="round">復元先のラウンド数（1以上）</param>
        /// <param name="cancelToken">キャンセルトークン</param>
        Task SetRound(int id, int round, CancellationToken cancelToken);
    }
}
