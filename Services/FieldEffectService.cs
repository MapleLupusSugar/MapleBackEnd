using System.Data;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Utils;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

/// <summary>フィールド効果の付与・剥奪を担当する。</summary>
public sealed class FieldEffectService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    IFieldEffectRepository fieldEffectRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    ILogger<FieldEffectService> logger) : IFieldEffectService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly IFieldEffectRepository _fieldEffectRepository = fieldEffectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly ILogger<FieldEffectService> _logger = logger;

    /// <inheritdoc />
    public async Task<FieldEffectResultKind> AddFieldEffect(
        int battleId,
        AddFieldEffectRequest request,
        CancellationToken cancellationToken)
    {
        _logger.WriteLog(3029, battleId, request.CasterId, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);
        try
        {
            if (!await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken))
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3030, battleId, request.CasterId, "RevisionUpdateRejected");
                return FieldEffectResultKind.StateConflict;
            }

            var before = await _battleStateRepository.GetBattleState(battleId, cancellationToken);
            var caster = before.Characters.SingleOrDefault(c => c.Id == request.CasterId);
            if (caster is null)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3030, battleId, request.CasterId, "CasterNotInBattle");
                return FieldEffectResultKind.StateConflict;
            }

            // 同名・同一範囲の効果も独立したレコードとして登録する。
            var dto = new FieldEffectDto
            {
                CasterId = request.CasterId,
                Name = request.Name,
                CenterX = request.CenterX,
                CenterY = request.CenterY,
                Radius = request.Radius,
                RemainingTurns = request.RemainingTurns,
                Description = request.Description
            };
            if (!await _fieldEffectRepository.AddFieldEffect(dto, cancellationToken))
            {
                throw new InvalidOperationException(ConstantValues.ExceptionMessage.FIELD_EFFECT_INSERT_FAILED);
            }

            var description = string.Format(ConstantValues.HistoryMessage.ADD_FIELD_EFFECT,
                dto.Name, caster.Name, dto.CenterX, dto.CenterY, dto.Radius);
            var revision = await SaveHistoryAndCommit(battleId, before, description, cancellationToken);
            _logger.WriteLog(3031, battleId, request.CasterId, revision);
            return FieldEffectResultKind.Success;
        }
        catch (Exception exception)
        {
            _logger.WriteLog(exception, 3032, battleId, request.CasterId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<FieldEffectResultKind> DeleteFieldEffect(
        int battleId,
        int fieldEffectId,
        DeleteFieldEffectRequest request,
        CancellationToken cancellationToken)
    {
        _logger.WriteLog(3033, battleId, fieldEffectId, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);
        try
        {
            if (!await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken))
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3034, battleId, fieldEffectId, "RevisionUpdateRejected");
                return FieldEffectResultKind.StateConflict;
            }

            var before = await _battleStateRepository.GetBattleState(battleId, cancellationToken);
            var effect = before.FieldEffects.SingleOrDefault(e => e.Id == fieldEffectId);
            if (effect is null)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3034, battleId, fieldEffectId, "FieldEffectNotInBattle");
                return FieldEffectResultKind.StateConflict;
            }

            if (!await _fieldEffectRepository.DeleteFieldEffect(fieldEffectId, cancellationToken))
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3034, battleId, fieldEffectId, "NoRowsDeleted");
                return FieldEffectResultKind.StateConflict;
            }

            var description = string.Format(ConstantValues.HistoryMessage.DELETE_FIELD_EFFECT, effect.Name, effect.Id);
            var revision = await SaveHistoryAndCommit(battleId, before, description, cancellationToken);
            _logger.WriteLog(3035, battleId, fieldEffectId, revision);
            return FieldEffectResultKind.Success;
        }
        catch (Exception exception)
        {
            _logger.WriteLog(exception, 3036, battleId, fieldEffectId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    private async Task<int> SaveHistoryAndCommit(
        int battleId, BattleStateDto before, string description, CancellationToken cancellationToken)
    {
        var after = await _battleStateRepository.GetBattleState(battleId, cancellationToken);
        await _operationHistoryRepository.CreateHistory(new OperationHistoryDto
        {
            BattleId = battleId,
            Description = description,
            BeforeSnapshot = BattleSnapshotSerializer.Serialize(before),
            AfterSnapshot = BattleSnapshotSerializer.Serialize(after)
        });
        await _transactionManager.Commit(cancellationToken);
        return after.Revision;
    }
}
