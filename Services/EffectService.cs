using System.Data;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

public sealed class EffectService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    IEffectRepository effectRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    ILogger<EffectService> logger) : IEffectService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly IEffectRepository _effectRepository = effectRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly ILogger<EffectService> _logger = logger;

    /// <inheritdoc />
    public async Task<EffectResultKind> AddEffect(int battleId, AddEffectRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ・トランザクション開始
        //TODO: ログ
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            //1-1.初手にRevision更新
           bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //1-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                //TODO:ログ
                await _transactionManager.Rollback(CancellationToken.None);
                
                return EffectResultKind.StateConflict;
            }

            //2.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //99.正常終了ログとコミット
            await _transactionManager.Commit(cancellationToken);
            return EffectResultKind.Success;

        }
        catch(Exception exception)
        {
            //e1.エラー発生時、エラーログとロールバック
            //TODO:ログ
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }

    }

    /// <inheritdoc />
    public async Task<EffectResultKind> DeleteEffect(int battleId, int effectId, DeleteEffectRequest request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}