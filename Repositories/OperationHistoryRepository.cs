using MapleAppInfra.Logging;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// 操作履歴の取得・登録および更新を担当するリポジトリクラス
    /// </summary>
    public sealed class OperationHistoryRepository(
        AppDbContext context,
        IMapleLogger<OperationHistoryRepository> logger
    ) : IOperationHistoryRepository
    {
        private readonly AppDbContext _dbContext = context;
        private readonly IMapleLogger<OperationHistoryRepository> _logger = logger;

        /// <inheritdoc/>
        public async Task CreateHistory(OperationHistoryDto dto)
        {
            //0.開始ログ、トランザクション内であることを確認
            //TODO:開始ログ
            EnsureTransactionActive(nameof(CreateHistory));

            //1.DTOからEntityへ変換
            var newEntity = new OperationHistory()
            {
                BattleId = dto.BattleId,
                Description = dto.Description,
                BeforeSnapshot = dto.BeforeSnapshot,
                AfterSnapshot = dto.AfterSnapshot,
                CreatedAt = DateTime.UtcNow,
                IsUndone = false
            };

            //2.新規操作で分岐するため、同じ戦闘のREDO対象を破棄
            await _dbContext.OperationHistories
                .Where(history => history.BattleId == dto.BattleId && history.IsUndone)
                .ExecuteDeleteAsync();

            //3.登録
            _dbContext.Add(newEntity);

            //4.保存
            await _dbContext.SaveChangesAsync();

            //99.終了ログと結果返却
            //TODO:ログ
            return;
            
        }

        public async Task<HistoryViewDto[]> GetHistories(int battleId)
        {
            //0.開始ログ、トランザクション内であることを確認
            //TODO:開始ログ
            EnsureTransactionActive(nameof(CreateHistory));

            //1.ある戦闘の操作履歴を時系列降順で取得
            var histories = await _dbContext.OperationHistories
                                        .AsNoTracking()
                                        .Where(hist => hist.BattleId == battleId)
                                        .OrderByDescending(hist => hist.CreatedAt)
                                        .Select(hist => new HistoryViewDto{ Description = hist.Description, IsUndone = hist.IsUndone})
                                        .ToArrayAsync();

            //99.終了ログと結果返却
            //TODO:ログ
            return histories;
        }

        public Task<BattleStateDto?> GetHistoryRedo(int battleId)
        {
            throw new NotImplementedException();
        }

        public Task<BattleStateDto?> GetHistoryUndo(int battleId)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 更新処理が呼び出し元のトランザクション内で実行されることを確認する。
        /// </summary>
        private void EnsureTransactionActive(string operation)
        {
            if (_dbContext.Database.CurrentTransaction is null)
            {
                //TODO:ログ
                throw new InvalidOperationException(
                    ExceptionMessage.FIELD_EFFECT_TRANSACTION_REQUIRED);//TODO:ここも適切なメッセージへ
            }
    }
    }
}
