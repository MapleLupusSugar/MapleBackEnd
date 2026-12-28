using System.Data;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Utils;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Services;

/// <summary>
/// フィールド効果の付与・剥奪を担当する。
/// </summary>
public sealed class FieldEffectService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    IFieldEffectRepository fieldEffectRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    IMapleLogger<FieldEffectService> logger) : IFieldEffectService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly IFieldEffectRepository _fieldEffectRepository = fieldEffectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly IMapleLogger<FieldEffectService> _logger = logger;

    /// <inheritdoc />
    public async Task<FieldEffectResultKind> AddFieldEffect(
        int battleId,
        AddFieldEffectRequest request,
        CancellationToken cancellationToken)
    {
        //0.開始ログ・トランザクション開始
        _logger.WriteLog(3029, battleId, request.CasterId, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);
        try
        {
            //1-1.初手にRevision更新
            if (!await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken))
            {
                //1-2.Revisionを更新できない場合は衝突のため操作拒否
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3030, battleId, request.CasterId, ConstantValues.LogReason.REVISION_UPDATE_REJECTED);
                return FieldEffectResultKind.StateConflict;
            }

            //2.更新前のSNAPSHOT取得
            var before = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //3-1.術者が指定した戦闘に属しているかSNAPSHOTで確認
            var caster = before.Characters.SingleOrDefault(c => c.Id == request.CasterId);
            if (caster is null)
            {
                //3-2.術者がいなければ操作拒否
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3030, battleId, request.CasterId, ConstantValues.LogReason.CASTER_NOT_IN_BATTLE);
                return FieldEffectResultKind.StateConflict;
            }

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

            //5.同名・同一範囲でも別のフィールド効果として新規登録
            if (!await _fieldEffectRepository.AddFieldEffect(dto, cancellationToken))
            {
                throw new InvalidOperationException(ConstantValues.ExceptionMessage.FIELD_EFFECT_INSERT_FAILED);
            }

            //6.履歴に残す効果名、術者名、中心座標、半径を設定
            var description = string.Format(ConstantValues.HistoryMessage.ADD_FIELD_EFFECT,
                dto.Name, caster.Name, dto.CenterX, dto.CenterY, dto.Radius);

            //7.更新後のSNAPSHOT取得・履歴登録・コミット
            var revision = await SaveHistoryAndCommit(battleId, before, description, cancellationToken);

            //99.正常終了ログ・返却
            _logger.WriteLog(3031, battleId, request.CasterId, revision);
            return FieldEffectResultKind.Success;
        }
        catch (Exception exception)
        {
            //e1.エラー発生時、エラーログとロールバック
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
        //0.開始ログ・トランザクション開始
        _logger.WriteLog(3033, battleId, fieldEffectId, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);
        try
        {
            //1-1.初手にRevision更新
            if (!await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken))
            {
                //1-2.Revisionを更新できない場合は衝突のため操作拒否
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3034, battleId, fieldEffectId, ConstantValues.LogReason.REVISION_UPDATE_REJECTED);
                return FieldEffectResultKind.StateConflict;
            }

            //2.更新前のSNAPSHOT取得
            var before = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //3-1.剥奪対象が指定した戦闘に存在するかSNAPSHOTで確認
            var effect = before.FieldEffects.SingleOrDefault(e => e.Id == fieldEffectId);
            if (effect is null)
            {
                //3-2.対象がなければ操作拒否
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3034, battleId, fieldEffectId, ConstantValues.LogReason.FIELD_EFFECT_NOT_IN_BATTLE);
                return FieldEffectResultKind.StateConflict;
            }

            //4-1.指定したIDのフィールド効果だけを削除
            if (!await _fieldEffectRepository.DeleteFieldEffect(fieldEffectId, cancellationToken))
            {
                //4-2.削除できなければロールバック
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3034, battleId, fieldEffectId, ConstantValues.LogReason.NO_ROWS_DELETED);
                return FieldEffectResultKind.StateConflict;
            }

            //5.同名の効果を区別できるよう履歴に効果名とIDを設定
            var description = string.Format(ConstantValues.HistoryMessage.DELETE_FIELD_EFFECT, effect.Name, effect.Id);

            //6.更新後のSNAPSHOT取得・履歴登録・コミット
            var revision = await SaveHistoryAndCommit(battleId, before, description, cancellationToken);

            //99.正常終了ログ・返却
            _logger.WriteLog(3035, battleId, fieldEffectId, revision);
            return FieldEffectResultKind.Success;
        }
        catch (Exception exception)
        {
            //e1.エラー発生時、エラーログとロールバック
            _logger.WriteLog(exception, 3036, battleId, fieldEffectId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    /// <summary>
    /// フィールド効果の更新前後のSNAPSHOTを履歴に登録し、トランザクションを確定する。
    /// </summary>
    /// <param name="battleId">戦闘ID</param>
    /// <param name="before">更新前の戦闘状態</param>
    /// <param name="description">操作履歴の説明</param>
    /// <param name="cancellationToken">キャンセルトークン</param>
    /// <returns>更新後のRevision</returns>
    private async Task<int> SaveHistoryAndCommit(
        int battleId, BattleStateDto before, string description, CancellationToken cancellationToken)
    {
        //1.更新後のSNAPSHOT取得
        var after = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

        //2.履歴登録
        await _operationHistoryRepository.CreateHistory(new OperationHistoryDto
        {
            BattleId = battleId,
            Description = description,
            BeforeSnapshot = BattleSnapshotSerializer.Serialize(before),
            AfterSnapshot = BattleSnapshotSerializer.Serialize(after)
        }, cancellationToken);

        //99.コミットと更新後のRevision返却
        await _transactionManager.Commit(cancellationToken);
        return after.Revision;
    }
}
