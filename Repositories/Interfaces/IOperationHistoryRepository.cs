using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 操作履歴の取得・登録および更新を担当するリポジトリインターフェース
    /// </summary>
    public interface IOperationHistoryRepository
    {

        /// <summary>
        /// 履歴を登録する。
        /// </summary>
        /// <param name="dto">登録用履歴DTO</param>
        /// <param name="cancellationToken">キャンセルトークン。</param>
        /// <returns>登録処理を表すタスク</returns>
        Task CreateHistory(OperationHistoryDto dto, CancellationToken cancellationToken);

        /// <summary>
        /// ある戦闘の操作履歴の概要を、時系列降順で返す。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <param name="cancellationToken">キャンセルトークン。</param>
        /// <returns>操作履歴の概要一覧。</returns>
        Task<HistoryViewDto[]> GetHistories(int battleId, CancellationToken cancellationToken);

        /// <summary>
        /// ある戦闘の操作履歴のうち、最新のUNDOできるもの1件のUNDO結果を返す。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <param name="cancellationToken">キャンセルトークン。</param>
        /// <returns>履歴IDと操作前のJSON。対象がなければnull。</returns>
        Task<(int Id, string Snapshot)?> GetHistoryUndo(int battleId, CancellationToken cancellationToken);

        /// <summary>
        /// ある戦闘の操作履歴のうち、最古のREDOできるもの1件のREDO結果を返す。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <param name="cancellationToken">キャンセルトークン。</param>
        /// <returns>履歴IDと操作後のJSON。対象がなければnull。</returns>
        Task<(int Id, string Snapshot)?> GetHistoryRedo(int battleId, CancellationToken cancellationToken);

        /// <summary>
        /// 復元した操作履歴の取り消し状態を更新する。
        /// </summary>
        /// <param name="historyId">取得済みの履歴ID。</param>
        /// <param name="isUndone">UNDO時はtrue、REDO時はfalse。</param>
        /// <param name="cancellationToken">キャンセルトークン。</param>
        /// <exception cref="InvalidOperationException">トランザクション未開始、または対象履歴が存在しない場合。</exception>
        Task UpdateIsUndone(int historyId, bool isUndone, CancellationToken cancellationToken);
    }
}
