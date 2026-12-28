using System.Data;
using MapleAppInfra.Logging;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;
using MapleBackEnd.Utils;

namespace MapleBackEnd.Services;

public sealed class EffectService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    IEffectRepository effectRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    IMapleLogger<EffectService> logger
) : IEffectService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly IEffectRepository _effectRepository = effectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly IMapleLogger<EffectService> _logger = logger;

    /// <inheritdoc />
    public async Task<EffectResultKind> AddEffect(int battleId, AddEffectRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ・トランザクション開始
        _logger.WriteLog(3021, battleId, request.CasterId, request.TargetIds.Length, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            //1-1.初手にRevision更新
           bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //1-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                _logger.WriteLog(3022, battleId, ConstantValues.LogReason.REVISION_UPDATE_REJECTED);
                await _transactionManager.Rollback(CancellationToken.None);
                
                return EffectResultKind.StateConflict;
            }

            //2.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //3.術者と対象がその戦闘に属しているか確認 SNAPSHOT応用
            var characterIdHash = snapshotBefore.Characters.Select(c => c.Id);
            if (!characterIdHash.Contains(request.CasterId)
                || !request.TargetIds.All(characterIdHash.Contains))
            {
                _logger.WriteLog(3022, battleId, ConstantValues.LogReason.CHARACTER_NOT_IN_BATTLE);
                //ダメなら拒否だ
                await _transactionManager.Rollback(CancellationToken.None);
                return EffectResultKind.StateConflict;
            }

            //4.リクエストボディを登録用DTOへ変換
            var dto = ConvertRequestToDto(request);

            //5.登録、同名なら上書きされる
            await _effectRepository.AddEffect(dto, cancellationToken);

            //6.更新後のSNAPSHOT取得
            var snapshotAfter = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //7.履歴登録
            string casterName = snapshotAfter.Characters.Single(c => c.Id == dto.CasterId).Name;
            string targetNames = string.Join(',',snapshotAfter.Characters.Where(c => dto.TargetIds.Contains(c.Id)).Select(c => c.Name));
            string effectName = dto.Name;
            var history = new OperationHistoryDto()
            {
                BattleId = battleId,
                Description = string.Format(ConstantValues.HistoryMessage.ADD_EFFECT, effectName, casterName, targetNames), 
                BeforeSnapshot = BattleSnapshotSerializer.Serialize(snapshotBefore),
                AfterSnapshot = BattleSnapshotSerializer.Serialize(snapshotAfter)
            };
            await _operationHistoryRepository.CreateHistory(history, cancellationToken);

            //99.コミットと正常終了ログ
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3023, battleId, snapshotAfter.Revision);
            return EffectResultKind.Success;

        }
        catch(Exception exception)
        {
            //e1.エラー発生時、エラーログとロールバック
            _logger.WriteLog(exception, 3024, battleId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }

    }

    /// <inheritdoc />
    public async Task<EffectResultKind> DeleteEffect(int battleId, int effectId, DeleteEffectRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ・トランザクション開始
        _logger.WriteLog(3025, battleId, effectId, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            //1-1.初手にRevision更新
           bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //1-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                _logger.WriteLog(3026, battleId, effectId, ConstantValues.LogReason.REVISION_UPDATE_REJECTED);
                await _transactionManager.Rollback(CancellationToken.None);
                
                return EffectResultKind.StateConflict;
            }

            //2.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //3-1.その効果って戦闘にあんのか！
            var targetEffect = snapshotBefore.Effects
                .FirstOrDefault(e => e.Id == effectId);

            //3-2.ないじゃん！
            if (targetEffect is null)
            {
                _logger.WriteLog(3026, battleId, effectId, ConstantValues.LogReason.EFFECT_NOT_IN_BATTLE);
                await _transactionManager.Rollback(CancellationToken.None);
                return EffectResultKind.StateConflict;
            }

            //4-1.削除
            bool isAffected = await _effectRepository.DeleteEffect(effectId, cancellationToken);

            //4-2.削除0件はなんなんでしょうね　ロールバック
            if (!isAffected)
            {
                _logger.WriteLog(3026, battleId, effectId, ConstantValues.LogReason.NO_ROWS_DELETED);
                await _transactionManager.Rollback(CancellationToken.None);
                return EffectResultKind.StateConflict;
            }

            //5.更新後のSNAPSHOT取得
            var snapshotAfter = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //6.履歴登録
            string targetName = snapshotBefore.Characters.Single(c => c.Id == targetEffect.TargetId).Name;
            string effectName = targetEffect.Name;
            var history = new OperationHistoryDto()
            {
                BattleId = battleId,
                Description = string.Format(ConstantValues.HistoryMessage.DELETE_EFFECT, effectName, targetName), 
                BeforeSnapshot = BattleSnapshotSerializer.Serialize(snapshotBefore),
                AfterSnapshot = BattleSnapshotSerializer.Serialize(snapshotAfter)
            };
            await _operationHistoryRepository.CreateHistory(history, cancellationToken);

            //99.コミットと正常終了ログ
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3027, battleId, effectId, snapshotAfter.Revision);
            return EffectResultKind.Success;

        }
        catch(Exception exception)
        {
            //e1.エラー発生時、エラーログとロールバック
            _logger.WriteLog(exception, 3028, battleId, effectId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    /// <summary>
    /// リクエストボディをDTOへ変換する。
    /// </summary>
    /// <param name="request">リクエストボディ</param>
    /// <returns>DTO</returns>
    private static EffectDto ConvertRequestToDto(AddEffectRequest request)
    {
        var dto = new EffectDto
        {
            CasterId = request.CasterId,
            TargetIds = request.TargetIds,
            Name = request.Name,
            Description = request.Description,
            RemainingTurns = request.RemainingTurns
        };

        return dto;
    }
}