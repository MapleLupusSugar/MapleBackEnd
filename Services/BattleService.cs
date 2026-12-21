using System.Data;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;

namespace MapleBackEnd.Services;

public sealed class BattleService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    ITransactionManager transactionManager,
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

        //1.トランザクション開始(取得なのでSNAPSHOTで)
        await _transactionManager.Begin(IsolationLevel.Snapshot, cancellationToken);

        try
        {  
            //2-1.テーブルのREVISION取得
            int? revisionCurrent = await _battleRepository.GetRevision(battleId, cancellationToken);

            //2-2.REVISION一致なら、データを返す必要はない
            if (requestQuery.Revision is not null && requestQuery.Revision == revisionCurrent)
            {
                await _transactionManager.Commit(cancellationToken);
                return (BattleStateResultKind.Unchanged, null);
            }
            //2-3.テーブルからREVISION=nullが帰ってきた場合も同様　そんな戦闘はないってこと
            else if(revisionCurrent is null)
            {
                await _transactionManager.Commit(cancellationToken);
                return (BattleStateResultKind.NotFound, null);
            }

            //3. 戦闘状態取得
            var battleState = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //4. レスポンスデータへの変換
            var responseData = new BattleResponseData()
            {
                Id = battleState.Id,
                //ここに変換処理を書いて
            };

            //99.コミット(要る？)、データ返却、終了ログ
            await _transactionManager.Commit(cancellationToken);
            return (BattleStateResultKind.Success, responseData);
            

        }
        catch
        {
            //e1.何かあった場合、ログを出しつつロールバック処理(取得だからいらないか？)
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }

        //99.終了ログ、データ返却
    }
}