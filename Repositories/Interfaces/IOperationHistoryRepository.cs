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
        /// <returns>登録成否</returns>
        Task CreateHistory(OperationHistoryDto dto);

        /// <summary>
        /// ある戦闘の操作履歴の概要を、時系列降順で返す。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <returns></returns>
        Task<HistoryViewDto[]> GetHistories(int battleId);

        /// <summary>
        /// ある戦闘の操作履歴のうち、最新のUNDOできるもの1件のUNDO結果を返す。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <returns></returns>
        Task<BattleStateDto?> GetHistoryUndo(int battleId);

        /// <summary>
        /// ある戦闘の操作履歴のうち、最古のREDOできるもの1件のREDO結果を返す。
        /// </summary>
        /// <param name="battleId">戦闘ID</param>
        /// <returns></returns>
        Task<BattleStateDto?> GetHistoryRedo(int battleId);
    }
}
