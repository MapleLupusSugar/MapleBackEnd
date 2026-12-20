using System.Data;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

public sealed class BattleService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    ITransactionManager transactionManager
    ILogger<BattleService> logger
) : IBattleService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly ILogger<BattleService> _logger = logger;

    public Task<BattleResponseData?> GetBattleData(int battleId, GetBattleRequest requestQuery, CancellationToken cancellationToken)
    {
        //0.開始ログ

        try
        {
            //1.トランザクション開始(取得なのでSNAPSHOTで)
            _transactionManager.Begin(IsolationLevel.Snapshot, cancellationToken);            
            

            //99.コミット(要る？)、データ返却
            _transactionManager.Commit(cancellationToken);
        }
        catch
        {
            //e1.何かあった場合、ログを出しつつロールバック処理(取得だからいらないか？)
            _transactionManager.Rollback(cancellationToken);
        }

        //99.終了ログ、データ返却
    }
}