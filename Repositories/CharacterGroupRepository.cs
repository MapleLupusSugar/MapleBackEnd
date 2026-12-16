using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// キャラクタグループリポジトリ
    /// </summary>
    public sealed class CharacterGroupRepository(
        AppDbContext dbContext,
        ILogger<CharacterGroupRepository> logger
    ) : ICharacterGroupRepository
    {
        private readonly AppDbContext _dbContext = dbContext;
        private readonly ILogger<CharacterGroupRepository> _logger = logger;

        /// <inheritdoc />
        public async Task<CharacterGroup?> GetFromId(int id, CancellationToken cancelToken)
        {
            _logger.GetCharacterGroupStarted(id);
            var result = await _dbContext.CharacterGroups.AsNoTracking()
                .FirstOrDefaultAsync(record => record.Id == id, cancelToken);

            _logger.GetCharacterGroupFinished(id, result is not null);
            return result;
        }

        /// <inheritdoc />
        public async Task<List<CharacterGroup>> GetFromBattleId(int battleId, CancellationToken cancelToken)
        {
            _logger.GetCharacterGroupsStarted(battleId);
            var results = await _dbContext.CharacterGroups.AsNoTracking()
                .Where(record => record.BattleId == battleId)
                .OrderBy(record => record.Id)
                .ToListAsync(cancelToken);

            _logger.GetCharacterGroupsFinished(battleId, results.Count);
            return results;
        }

        /// <inheritdoc />
        public async Task TransitStatus(int groupId, CancellationToken cancelToken)
        {
            _logger.GroupTransitionStarted(groupId);
            EnsureUpdateTransaction(nameof(TransitStatus), groupId);

            // 判定と遷移を同一SQLで行い、行動済のレコードは更新対象から外す。
            var affectedRows = await _dbContext.CharacterGroups
                .Where(group => group.Id == groupId &&
                    (group.Status == CharacterGroupStatus.STANDBY || group.Status == CharacterGroupStatus.ACTIVE))
                .ExecuteUpdateAsync(setters => setters.SetProperty(group => group.Status,
                    group => group.Status == CharacterGroupStatus.STANDBY
                        ? CharacterGroupStatus.ACTIVE
                        : CharacterGroupStatus.DONE), cancelToken);

            EnsureUpdatedRows(nameof(TransitStatus), groupId, 1, affectedRows);
            _logger.GroupUpdateFinished(nameof(TransitStatus), groupId, affectedRows);
        }

        /// <inheritdoc />
        public async Task SetStatuses(int battleId, Dictionary<int, CharacterGroupStatus> statuses, CancellationToken cancelToken)
        {
            _logger.GroupRestoreStarted(battleId);
            EnsureUpdateTransaction(nameof(SetStatuses), battleId);

            // 検証と更新に同じ復元データを使用する。
            var targets = statuses.ToArray();
            if (targets.Any(pair => !Enum.IsDefined(pair.Value)) ||
                targets.Count(pair => pair.Value == CharacterGroupStatus.ACTIVE) > 1)
            {
                _logger.GroupRestoreInvalidStatus(battleId);
                throw new InvalidOperationException(ExceptionMessage.GROUP_STATUS_INVALID);
            }

            var groupIds = await _dbContext.CharacterGroups.AsNoTracking()
                .Where(group => group.BattleId == battleId)
                .Select(group => group.Id)
                .ToListAsync(cancelToken);

            if (!groupIds.ToHashSet().SetEquals(targets.Select(pair => pair.Key)))
            {
                _logger.GroupRestoreInvalidIds(battleId, groupIds.Count, targets.Length);
                throw new InvalidOperationException(ExceptionMessage.GROUP_IDS_MISMATCH);
            }

            _logger.GroupRestoreValidated(battleId, targets.Length);

            // UX_CHARACTER_GROUP_ACTINGを守るため、旧ACTIVEの解除を新ACTIVEの設定より先に完了する。
            var orderedStatuses = new[] { CharacterGroupStatus.STANDBY, CharacterGroupStatus.DONE, CharacterGroupStatus.ACTIVE };
            foreach (var status in orderedStatuses)
            {
                var ids = targets.Where(pair => pair.Value == status).Select(pair => pair.Key);
                // SQL Serverのパラメータ数上限を考慮し、対象IDを分割する。
                foreach (var batch in ids.Chunk(1000))
                {
                    var affectedRows = await _dbContext.CharacterGroups
                        .Where(group => group.BattleId == battleId && batch.Contains(group.Id))
                        .ExecuteUpdateAsync(setters => setters.SetProperty(group => group.Status, status), cancelToken);

                    EnsureUpdatedRows(nameof(SetStatuses), battleId, batch.Length, affectedRows);
                    _logger.GroupRestoreBatchFinished(battleId, (byte)status, affectedRows);
                }
            }

            _logger.GroupUpdateFinished(nameof(SetStatuses), battleId, targets.Length);
        }

        /// <inheritdoc />
        public async Task ResetStatuses(int battleId, CancellationToken cancelToken)
        {
            _logger.GroupResetStarted(battleId);
            EnsureUpdateTransaction(nameof(ResetStatuses), battleId);

            var groups = _dbContext.CharacterGroups.Where(group => group.BattleId == battleId);
            var expectedRows = await groups.AsNoTracking().CountAsync(cancelToken);
            var affectedRows = await groups.ExecuteUpdateAsync(setters => setters
                .SetProperty(group => group.Status, CharacterGroupStatus.STANDBY), cancelToken);

            EnsureUpdatedRows(nameof(ResetStatuses), battleId, expectedRows, affectedRows);
            _logger.GroupUpdateFinished(nameof(ResetStatuses), battleId, affectedRows);
        }

        /// <summary>
        /// 更新SQLが呼び出し元のトランザクション内で実行されることを確認する。
        /// </summary>
        private void EnsureUpdateTransaction(string operation, int targetId)
        {
            if (_dbContext.Database.CurrentTransaction is null)
            {
                _logger.GroupTransactionMissing(operation, targetId);
                throw new InvalidOperationException(ExceptionMessage.GROUP_TRANSACTION_REQUIRED);
            }
        }

        /// <summary>
        /// 更新件数の不一致を呼び出し元に通知し、ロールバックを委ねる。
        /// </summary>
        private void EnsureUpdatedRows(string operation, int targetId, int expectedRows, int affectedRows)
        {
            if (affectedRows != expectedRows)
            {
                _logger.GroupUnexpectedRows(operation, targetId, expectedRows, affectedRows);
                throw new InvalidOperationException(ExceptionMessage.GROUP_UPDATE_ROW_COUNT_INVALID);
            }
        }
    }
}
