using System.Data;
using System.Text.Json;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

public sealed class GroupService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    ICharacterRepository characterRepository,
    IOperationHistoryRepository operationHistoryRepository,
    IEffectRepository effectRepository,
    ITransactionManager transactionManager,
    ILogger<GroupService> logger
) : IGroupService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly ICharacterRepository _characterRepository = characterRepository;
    private readonly IEffectRepository _effectRepository = effectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly ILogger<GroupService> _logger = logger;

    ///<inheritdoc/>
    public async Task<TransitStatusResultKind> TransitStatus(int battleId, int groupId, TransitStatusRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ、トランザクション開始
        //TODO:ログ
        await _transactionManager.Begin(IsolationLevel.ReadUncommitted, cancellationToken);

        try
        {
            //2-1.初手にRevision更新
            bool isSuceedAddRevision = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //2-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!isSuceedAddRevision)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                return TransitStatusResultKind.StateConflict;
            }

            //3.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //4.グループがその戦闘に属しているか確認 SNAPSHOT応用
            var targetGroup = snapshotBefore.Groups.FirstOrDefault(g => g.Id == groupId);
            if(targetGroup is null)
            {
                //いないなら拒否だ
                await _transactionManager.Rollback(CancellationToken.None);
                return TransitStatusResultKind.StateConflict;
            }

            //5-1.行動状態遷移
            var isSuceedTransit = await _characterRepository.TransitStatus(groupId, cancellationToken);
            //5-2.遷移できなかったんだね。じゃあダメ
            if (!isSuceedTransit)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                return TransitStatusResultKind.StateConflict;
            }

            //6-1.手番開始処理だったのか？これ
            if(targetGroup.Status == (byte)CharacterGroupStatus.STANDBY)
            {
                //6-2.じゃあ減算をしないとね
                await _effectRepository.SubtractRemainingByGroup(groupId, cancellationToken);
            }

            //7.更新後のSNAPSHOTを取得
            var snapshotAfter = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //8.操作履歴登録
            var history = new OperationHistoryDto()
            {
                BattleId = battleId,
                Description = "手番状態遷移", //TODO:後で定数にしたい
                BeforeSnapshot = JsonSerializer.Serialize(snapshotBefore),
                AfterSnapshot = JsonSerializer.Serialize(snapshotAfter)
            };
            _ = await _operationHistoryRepository.CreateHistory(history);

            //99.コミット、終了ログ、結果返却
            await _transactionManager.Commit(cancellationToken);
            return TransitStatusResultKind.Success;
        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理
            //TODO:ログ
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }
}