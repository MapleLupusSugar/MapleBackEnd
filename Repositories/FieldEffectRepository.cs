using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories;

/// <summary>
/// フィールド効果の生成・削除および残りターン数の更新を担当する。
/// </summary>
public sealed class FieldEffectRepository(
    AppDbContext dbContext,
    ILogger<FieldEffectRepository> logger
) : IFieldEffectRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<FieldEffectRepository> _logger = logger;

    /// <inheritdoc />
    public async Task<bool> AddFieldEffect(
        FieldEffectDto fEffect,
        CancellationToken cancellationToken)
    {
        _logger.FieldEffectOperationStarted(nameof(AddFieldEffect), fEffect.CasterId);
        EnsureTransactionActive(nameof(AddFieldEffect));

        // 同名・同一範囲の効果も許容するため、常に新規登録する。
        _dbContext.FieldEffects.Add(new FieldEffect
        {
            CasterId = fEffect.CasterId,
            Name = fEffect.Name,
            RemainingTurns = fEffect.RemainingTurns,
            CenterX = fEffect.CenterX,
            CenterY = fEffect.CenterY,
            Radius = fEffect.Radius,
            Description = fEffect.Description
        });

        var affectedRows = await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.FieldEffectOperationFinished(nameof(AddFieldEffect), affectedRows);
        return affectedRows == 1;
    }

    /// <inheritdoc />
    public async Task SubtractRemainingByGroup(
        int groupId,
        CancellationToken cancellationToken)
    {
        _logger.FieldEffectOperationStarted(nameof(SubtractRemainingByGroup), groupId);
        EnsureTransactionActive(nameof(SubtractRemainingByGroup));

        // 指定グループに所属するキャラクタが術者となっている効果を対象とする。
        var fieldEffects = _dbContext.FieldEffects.Where(fieldEffect =>
            _dbContext.Characters.Any(character =>
                character.Id == fieldEffect.CasterId &&
                character.GroupId == groupId));

        // CHECK制約に抵触しないよう、残り1ターンの効果を先に削除する。
        var deletedRows = await fieldEffects
            .Where(fieldEffect => fieldEffect.RemainingTurns == 1)
            .ExecuteDeleteAsync(cancellationToken);

        // 残り2ターン以上だけを減算し、永続効果（null）は変更しない。
        var updatedRows = await fieldEffects
            .Where(fieldEffect => fieldEffect.RemainingTurns >= 2)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    fieldEffect => fieldEffect.RemainingTurns,
                    fieldEffect => fieldEffect.RemainingTurns - 1),
                cancellationToken);

        _logger.FieldEffectTurnsUpdated(groupId, deletedRows, updatedRows);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteFieldEffect(
        int fEffectId,
        CancellationToken cancellationToken)
    {
        _logger.FieldEffectOperationStarted(nameof(DeleteFieldEffect), fEffectId);
        EnsureTransactionActive(nameof(DeleteFieldEffect));

        var affectedRows = await _dbContext.FieldEffects
            .Where(fieldEffect => fieldEffect.Id == fEffectId)
            .ExecuteDeleteAsync(cancellationToken);

        _logger.FieldEffectOperationFinished(nameof(DeleteFieldEffect), affectedRows);
        return affectedRows == 1;
    }

    /// <summary>
    /// 更新処理が呼び出し元のトランザクション内で実行されることを確認する。
    /// </summary>
    private void EnsureTransactionActive(string operation)
    {
        if (_dbContext.Database.CurrentTransaction is null)
        {
            _logger.FieldEffectTransactionMissing(operation);
            throw new InvalidOperationException(
                ExceptionMessage.FIELD_EFFECT_TRANSACTION_REQUIRED);
        }
    }
}
