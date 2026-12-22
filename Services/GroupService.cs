using System.Data;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

public sealed class GroupService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    ICharacterRepository characterRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    ILogger<GroupService> logger
) : IGroupService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly ICharacterRepository _characterRepository = characterRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly ILogger<GroupService> _logger = logger;

    ///<inheritdoc/>
    public async Task<bool> TransitStatus(int groupId, TransitStatusRequest request, CancellationToken cancellationToken)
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
                return IncrementRoundResultKind.RevisionConflict;
            }

            //3.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);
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