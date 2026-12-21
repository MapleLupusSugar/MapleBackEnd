using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories;

/// <summary>
/// 戦闘のラウンドおよびREVISIONを操作するリポジトリクラス。
/// </summary>
public sealed class BattleRepository(
    AppDbContext dbContext,
    ILogger<BattleRepository> logger
) : IBattleRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<BattleRepository> _logger = logger;

    /// <inheritdoc />
    public async Task<int?> GetRevision(
        int battleId,
        CancellationToken cancellationToken)
    {
        _logger.RepositoryGetRevisionStarted(battleId);

        // 存在しない場合はnullを返し、REVISION=0と区別する。
        var revision = await _dbContext.Battles
            .AsNoTracking()
            .Where(battle => battle.Id == battleId)
            .Select(battle => (int?)battle.Revision)
            .SingleOrDefaultAsync(cancellationToken);

        _logger.RepositoryGetRevisionFinished(battleId, revision);
        return revision;
    }

    /// <inheritdoc />
    public async Task<bool> IncrementRound(
        int battleId,
        CancellationToken cancellationToken)
    {
        _logger.RepositoryIncrementRoundStarted(battleId);
        EnsureTransactionActive(nameof(IncrementRound), battleId);

        // 指定された戦闘のラウンド数を1加算する。
        var affectedRows = await _dbContext.Battles
            .Where(battle => battle.Id == battleId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    battle => battle.Round,
                    battle => battle.Round + 1),
                cancellationToken);

        _logger.RepositoryBattleUpdateFinished(
            nameof(IncrementRound), battleId, affectedRows);

        return affectedRows == 1;
    }

    /// <inheritdoc />
    public async Task<bool> IncrementRevision(
        int battleId,
        int expectedRevision,
        CancellationToken cancellationToken)
    {
        _logger.RepositoryIncrementRevisionStarted(battleId);
        EnsureTransactionActive(nameof(IncrementRevision), battleId);

        // REVISIONが一致する場合に限り、条件付きUPDATEで原子的に加算する。
        var affectedRows = await _dbContext.Battles
            .Where(battle =>
                battle.Id == battleId &&
                battle.Revision == expectedRevision)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    battle => battle.Revision,
                    battle => battle.Revision + 1),
                cancellationToken);

        _logger.RepositoryBattleUpdateFinished(
            nameof(IncrementRevision), battleId, affectedRows);

        return affectedRows == 1;
    }

    /// <summary>
    /// 更新処理が呼び出し元のトランザクション内で実行されることを確認する。
    /// </summary>
    /// <param name="operation">実行中の操作名。</param>
    /// <param name="battleId">対象の戦闘ID。</param>
    /// <exception cref="InvalidOperationException">
    /// DBトランザクションが開始されていない場合。
    /// </exception>
    private void EnsureTransactionActive(string operation, int battleId)
    {
        if (_dbContext.Database.CurrentTransaction is null)
        {
            _logger.RepositoryBattleTransactionMissing(operation, battleId);
            throw new InvalidOperationException(
                ExceptionMessage.BATTLE_TRANSACTION_REQUIRED);
        }
    }
}
