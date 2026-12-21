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

    public async Task<(BattleStateResultKind, BattleResponseData?)> GetBattleData(int battleId, GetBattleRequest requestQuery, CancellationToken cancellationToken)
    {
        //0.開始ログ

        try
        {
            //1.トランザクション開始(取得なのでSNAPSHOTで)
            await _transactionManager.Begin(IsolationLevel.Snapshot, cancellationToken);
            
            //2.リクエストにREVISIONがあるなら、初回取得ではないので検証
            if(requestQuery.Revision is not null)
            {
                //2-1.テーブルのREVISION取得
                int? revisionCurrent = await _battleRepository.GetRevision(battleId, cancellationToken);

                //2-2.REVISION一致なら、データを返す必要はない
                if (requestQuery.Revision == revisionCurrent)
                {
                    return (BattleStateResultKind.Unchanged, null);
                }
                //2-3.テーブルからREVISION=nullが帰ってきた場合も同様　そんな戦闘はないってこと
                else if(revisionCurrent is null)
                {
                    return (BattleStateResultKind.NotFound, null);
                }
            }

            //3. 戦闘状態取得
            var battleState = await _battleStateRepository.GetBattleState();

            //99.コミット(要る？)、データ返却、終了ログ
            await _transactionManager.Commit(cancellationToken);
            

        }
        catch
        {
            //e1.何かあった場合、ログを出しつつロールバック処理(取得だからいらないか？)
            await _transactionManager.Rollback(cancellationToken);
        }

        //99.終了ログ、データ返却
    }
}