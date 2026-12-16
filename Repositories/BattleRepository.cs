using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// Battleリポジトリクラス
    /// 更新は呼び出し元のトランザクションで実行し、コミットは行わない。
    /// </summary>
    public sealed class BattleRepository(
        AppDbContext dbContext,
        ILogger<BattleRepository> logger
    ) : IBattleRepository
    {
        /// <summary>
        /// DBコンテキスト
        /// </summary>
        private readonly AppDbContext _dbContext = dbContext;

        /// <summary>
        /// ロガー
        /// </summary>
        private readonly ILogger<BattleRepository> _logger = logger;

        /// <inheritdoc />
        public async Task<Battle?> GetFromId(int id, CancellationToken cancelToken)
        {
            _logger.RepositoryGetBattleFromIdStarted(id);

            // 更新後の値もDBから取得できるよう、変更追跡は行わない。
            var battle = await _dbContext.Battles.AsNoTracking()
                .FirstOrDefaultAsync(record => record.Id == id, cancellationToken: cancelToken);

            _logger.RepositoryGetBattleFromIdFinished(id, battle is not null);
            return battle;
        }

        /// <inheritdoc />
        public async Task AddRound(int id, CancellationToken cancelToken)
        {
            _logger.RepositoryAddRoundStarted(id);
            EnsureUpdateTransaction(nameof(AddRound), id);

            // DB側の現在値を加算する。REVISIONは共通更新処理で別途加算する。
            var affectedRows = await _dbContext.Battles
                .Where(record => record.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(record => record.Round, record => record.Round + 1),
                    cancelToken);

            EnsureSingleUpdatedRow(nameof(AddRound), id, affectedRows);
            _logger.RepositoryBattleUpdateFinished(nameof(AddRound), id, affectedRows);
        }

        /// <inheritdoc />
        public async Task AddRevision(int id, CancellationToken cancelToken)
        {
            _logger.RepositoryAddRevisionStarted(id);
            EnsureUpdateTransaction(nameof(AddRevision), id);

            // 復元値ではなくDB側の現在値を加算する。
            var affectedRows = await _dbContext.Battles
                .Where(record => record.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(record => record.Revision, record => record.Revision + 1),
                    cancelToken);

            EnsureSingleUpdatedRow(nameof(AddRevision), id, affectedRows);
            _logger.RepositoryBattleUpdateFinished(nameof(AddRevision), id, affectedRows);
        }

        /// <inheritdoc />
        public async Task SetRound(int id, int round, CancellationToken cancelToken)
        {
            _logger.RepositorySetRoundStarted(id, round);
            EnsureUpdateTransaction(nameof(SetRound), id);

            // Undo・RedoではROUNDのみを復元し、REVISIONには触れない。
            var affectedRows = await _dbContext.Battles
                .Where(record => record.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(record => record.Round, round),
                    cancelToken);

            EnsureSingleUpdatedRow(nameof(SetRound), id, affectedRows);
            _logger.RepositoryBattleUpdateFinished(nameof(SetRound), id, affectedRows);
        }

        /// <summary>
        /// 更新処理が呼び出し元の明示的なDBトランザクション内であることを確認する。
        /// ExecuteUpdateAsyncの意図しない単独コミットを防止する。
        /// </summary>
        private void EnsureUpdateTransaction(string operation, int id)
        {
            if (_dbContext.Database.CurrentTransaction is null)
            {
                _logger.RepositoryBattleTransactionMissing(operation, id);
                throw new InvalidOperationException(ExceptionMessage.BATTLE_TRANSACTION_REQUIRED);
            }
        }

        /// <summary>
        /// 主キーで指定した戦闘レコードが正しく1件更新されたことを確認する。
        /// 異常時は呼び出し元でトランザクションをロールバックする。
        /// </summary>
        private void EnsureSingleUpdatedRow(string operation, int id, int affectedRows)
        {
            if (affectedRows != 1)
            {
                _logger.RepositoryBattleUnexpectedRows(operation, id, affectedRows);
                throw new InvalidOperationException(ExceptionMessage.BATTLE_UPDATE_ROW_COUNT_INVALID);
            }
        }
    }
}
