using MapleBackEnd.Models.Dtos;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 操作履歴の取得・登録および更新を担当するリポジトリインターフェース
    /// </summary>
    public interface IOperationHistoryRepository
    {
        Task GetHistory();

        /// <summary>
        /// 履歴を登録する。
        /// </summary>
        /// <param name="dto">登録用履歴DTO</param>
        /// <returns>登録成否</returns>
        Task<bool> CreateHistory(OperationHistoryDto dto);

        Task UpdateHistory();
    }
}
