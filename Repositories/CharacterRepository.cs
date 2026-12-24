using MapleBackEnd.Constants;
using MapleBackEnd.Utils;
using MapleBackEnd.Models;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Repositories;

/// <summary>
/// キャラクタグループの行動状態を操作するリポジトリクラス。
/// </summary>
public sealed class CharacterRepository(
    AppDbContext dbContext,
    IMapleLogger<CharacterRepository> logger
) : ICharacterRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapleLogger<CharacterRepository> _logger = logger;

    /// <inheritdoc />
    public async Task<bool> TransitStatus(
        int groupId,
        CancellationToken cancellationToken)
    {
        _logger.WriteLog(4020, groupId);
        EnsureTransactionActive(nameof(TransitStatus), groupId);

        // STANDBYからACTIVE、ACTIVEからDONEへの遷移のみを許可する。
        // DONEはWHERE条件に含めず、他グループのACTIVE状態も確認しない。
        var affectedRows = await _dbContext.CharacterGroups
            .Where(group =>
                group.Id == groupId &&
                (group.Status == CharacterGroupStatus.STANDBY ||
                 group.Status == CharacterGroupStatus.ACTIVE))
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    group => group.Status,
                    group => group.Status == CharacterGroupStatus.STANDBY
                        ? CharacterGroupStatus.ACTIVE
                        : CharacterGroupStatus.DONE),
                cancellationToken);

        _logger.WriteLog(4025, nameof(TransitStatus), groupId, affectedRows);

        return affectedRows == 1;
    }

    /// <inheritdoc />
    public async Task InitStatus(
        int battleId,
        CancellationToken cancellationToken)
    {
        _logger.WriteLog(4022, battleId);
        EnsureTransactionActive(nameof(InitStatus), battleId);

        // 指定戦闘に所属する全グループを未行動状態に戻す。
        var affectedRows = await _dbContext.CharacterGroups
            .Where(group => group.BattleId == battleId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    group => group.Status,
                    CharacterGroupStatus.STANDBY),
                cancellationToken);

        _logger.WriteLog(4025, nameof(InitStatus), battleId, affectedRows);
    }

    /// <summary>
    /// 更新処理が呼び出し元のトランザクション内で実行されることを確認する。
    /// </summary>
    /// <param name="operation">実行中の操作名。</param>
    /// <param name="targetId">操作対象のグループIDまたは戦闘ID。</param>
    /// <exception cref="InvalidOperationException">
    /// DBトランザクションが開始されていない場合。
    /// </exception>
    private void EnsureTransactionActive(string operation, int targetId)
    {
        if (_dbContext.Database.CurrentTransaction is null)
        {
            _logger.WriteLog(4026, operation, targetId);
            throw new InvalidOperationException(
                ExceptionMessage.GROUP_TRANSACTION_REQUIRED);
        }
    }
}
