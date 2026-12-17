using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories;

/// <summary>
/// キャラクタ効果の付与・剥奪および残りターン数の更新を担当する。
/// </summary>
public sealed class EffectRepository(
    AppDbContext dbContext,
    ILogger<EffectRepository> logger
) : IEffectRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<EffectRepository> _logger = logger;

    /// <inheritdoc />
    public async Task<int> AddEffect(
        EffectDto effect,
        CancellationToken cancellationToken)
    {
        _logger.EffectAddStarted(effect.CasterId, effect.TargetIds.Length);
        EnsureTransactionActive(nameof(AddEffect));

        var affectedRows = 0;
        foreach (var targetId in effect.TargetIds)
        {
            // DBの照合順序で同名判定し、既存の効果IDを維持する。
            // 更新対象が存在しない場合もキー範囲を保護し、INSERTとの競合を防ぐ。
            affectedRows += await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                $"""
                UPDATE dbo.EFFECT WITH (UPDLOCK, HOLDLOCK)
                SET CASTER_ID = {effect.CasterId},
                    REMAINING_TURNS = {effect.RemainingTurns},
                    DESCRIPTION = {effect.Description}
                WHERE TARGET_ID = {targetId} AND NAME = {effect.Name};

                IF @@ROWCOUNT = 0
                BEGIN
                    INSERT INTO dbo.EFFECT
                        (CASTER_ID, TARGET_ID, NAME, REMAINING_TURNS, DESCRIPTION)
                    VALUES
                        ({effect.CasterId}, {targetId}, {effect.Name},
                         {effect.RemainingTurns}, {effect.Description});
                END;
                """,
                cancellationToken);
        }

        _logger.EffectOperationFinished(nameof(AddEffect), affectedRows);
        return affectedRows;
    }

    /// <inheritdoc />
    public async Task SubtractRemainingByGroup(
        int groupId,
        CancellationToken cancellationToken)
    {
        _logger.EffectOperationStarted(nameof(SubtractRemainingByGroup), groupId);
        EnsureTransactionActive(nameof(SubtractRemainingByGroup));

        // 指定グループの所属キャラクタが術者となっている効果を対象とする。
        var effects = _dbContext.Effects.Where(effect =>
            _dbContext.Characters.Any(character =>
                character.Id == effect.CasterId &&
                character.GroupId == groupId));

        // CHECK制約に抵触しないよう、残り1ターンの効果を先に削除する。
        var deletedRows = await effects
            .Where(effect => effect.RemainingTurns == 1)
            .ExecuteDeleteAsync(cancellationToken);

        // 残り2ターン以上だけを減算し、永続効果（null）は変更しない。
        var updatedRows = await effects
            .Where(effect => effect.RemainingTurns >= 2)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    effect => effect.RemainingTurns,
                    effect => effect.RemainingTurns - 1),
                cancellationToken);

        _logger.EffectTurnsUpdated(groupId, deletedRows, updatedRows);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteEffect(
        int effectId,
        CancellationToken cancellationToken)
    {
        _logger.EffectOperationStarted(nameof(DeleteEffect), effectId);
        EnsureTransactionActive(nameof(DeleteEffect));

        var affectedRows = await _dbContext.Effects
            .Where(effect => effect.Id == effectId)
            .ExecuteDeleteAsync(cancellationToken);

        _logger.EffectOperationFinished(nameof(DeleteEffect), affectedRows);
        return affectedRows == 1;
    }

    /// <inheritdoc />
    public async Task ClearEffectByTarget(
        int targetId,
        CancellationToken cancellationToken)
    {
        _logger.EffectOperationStarted(nameof(ClearEffectByTarget), targetId);
        EnsureTransactionActive(nameof(ClearEffectByTarget));

        var affectedRows = await _dbContext.Effects
            .Where(effect => effect.TargetId == targetId)
            .ExecuteDeleteAsync(cancellationToken);

        _logger.EffectOperationFinished(nameof(ClearEffectByTarget), affectedRows);
    }

    /// <summary>
    /// 更新処理が呼び出し元のトランザクション内で実行されることを確認する。
    /// </summary>
    private void EnsureTransactionActive(string operation)
    {
        if (_dbContext.Database.CurrentTransaction is null)
        {
            _logger.EffectTransactionMissing(operation);
            throw new InvalidOperationException(
                ExceptionMessage.EFFECT_TRANSACTION_REQUIRED);
        }
    }
}
