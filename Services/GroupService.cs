using System.Data;
using MapleAppInfra.Logging;
using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;
using MapleBackEnd.Utils;

namespace MapleBackEnd.Services;

public sealed class GroupService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    ICharacterRepository characterRepository,
    IOperationHistoryRepository operationHistoryRepository,
    IEffectRepository effectRepository,
    IFieldEffectRepository fieldEffectRepository,
    ITransactionManager transactionManager,
    IMapleLogger<GroupService> logger
) : IGroupService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly ICharacterRepository _characterRepository = characterRepository;
    private readonly IEffectRepository _effectRepository = effectRepository;
    private readonly IFieldEffectRepository _fieldEffectRepository = fieldEffectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly IMapleLogger<GroupService> _logger = logger;

    ///<inheritdoc/>
    public async Task<TransitStatusResultKind> TransitStatus(int battleId, int groupId, TransitStatusRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ、トランザクション開始
        _logger.WriteLog(3011, battleId, groupId, request.Revision);
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            //2-1.初手にRevision更新
            bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //2-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3012, battleId, groupId,
                    nameof(TransitStatusResultKind.StateConflict), ConstantValues.LogReason.REVISION_UPDATE_REJECTED);
                return TransitStatusResultKind.StateConflict;
            }

            //3.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //4.グループがその戦闘に属しているか確認 SNAPSHOT応用
            var targetGroup = snapshotBefore.Groups.FirstOrDefault(g => g.Id == groupId);
            if(targetGroup is null)
            {
                //ダメなら拒否だ
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3012, battleId, groupId,
                    nameof(TransitStatusResultKind.StateConflict), ConstantValues.LogReason.GROUP_NOT_IN_BATTLE);
                return TransitStatusResultKind.StateConflict;
            }

            //5-1.これは行動開始なのか？
            bool isTurnStart = targetGroup.Status == (byte)CharacterGroupStatus.STANDBY;
            //5-2.行動開始なら、他にActiveが居てはならない
            if (isTurnStart && snapshotBefore.Groups.Any(
                    g => g.Status == (byte)CharacterGroupStatus.ACTIVE))
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3012, battleId, groupId,
                    nameof(TransitStatusResultKind.InvalidTransition), ConstantValues.LogReason.ANOTHER_GROUP_ACTIVE);
                return TransitStatusResultKind.InvalidTransition;
            }

            //6-1.行動状態遷移
            var statusTransitioned = await _characterRepository.TransitStatus(groupId, cancellationToken);
            //6-2.遷移できなかったんだね。じゃあダメ
            if (!statusTransitioned)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3016, battleId, groupId);
                return TransitStatusResultKind.InvalidTransition;
            }

            _logger.WriteLog(3013, battleId, groupId, isTurnStart);

            //7-1.手番開始処理だったのか？これ
            if(isTurnStart)
            {
                //7-2.じゃあ減算をしないとね
                await _effectRepository.SubtractRemainingByGroup(groupId, cancellationToken);
                await _fieldEffectRepository.SubtractRemainingByGroup(groupId, cancellationToken);
            }

            //8.更新後のSNAPSHOTを取得
            var snapshotAfter = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //9.操作履歴登録
            var beforeStatus = targetGroup.Status;
            var history = new OperationHistoryDto()
            {
                BattleId = battleId,
                Description = string.Format(
                    ConstantValues.HistoryMessage.TRANSIT_STATUS,
                    targetGroup.Name,
                    beforeStatus == (byte)CharacterGroupStatus.STANDBY 
                        ? ConstantValues.HistoryMessage.TURN_START
                        : ConstantValues.HistoryMessage.TURN_END),
                BeforeSnapshot = BattleSnapshotSerializer.Serialize(snapshotBefore),
                AfterSnapshot = BattleSnapshotSerializer.Serialize(snapshotAfter)
            };

            await _operationHistoryRepository.CreateHistory(history, cancellationToken);

            //99.コミット、終了ログ、結果返却
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3014, battleId, groupId, snapshotAfter.Revision);
            return TransitStatusResultKind.Success;
        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理
            _logger.WriteLog(exception, 3015, battleId, groupId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }
}