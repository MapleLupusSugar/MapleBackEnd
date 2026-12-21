using System.Data;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Dtos;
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
        _logger.ServiceGetBattleDataStarted(battleId, requestQuery.Revision);

        //1.トランザクション開始(取得なのでSNAPSHOTで)
        await _transactionManager.Begin(IsolationLevel.Snapshot, cancellationToken);

        try
        {  
            //2-1.テーブルのREVISION取得
            int? revisionCurrent = await _battleRepository.GetRevision(battleId, cancellationToken);
            _logger.ServiceGetBattleDataRevisionChecked(battleId, requestQuery.Revision, revisionCurrent);

            //2-2.REVISION一致なら、データを返す必要はない
            if (requestQuery.Revision is not null && requestQuery.Revision == revisionCurrent)
            {
                await _transactionManager.Commit(cancellationToken);
                _logger.ServiceGetBattleDataFinished(battleId, nameof(BattleStateResultKind.Unchanged));
                return (BattleStateResultKind.Unchanged, null);
            }
            //2-3.テーブルからREVISION=nullが帰ってきた場合も同様　そんな戦闘はないってこと
            else if(revisionCurrent is null)
            {
                await _transactionManager.Commit(cancellationToken);
                _logger.ServiceGetBattleDataFinished(battleId, nameof(BattleStateResultKind.NotFound));
                return (BattleStateResultKind.NotFound, null);
            }

            //3. 戦闘状態取得
            var battleState = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //4. レスポンスデータへの変換
            _logger.ServiceGetBattleDataMappingStarted(battleId);
            var responseData = ToResponseData(battleState);

            //99.コミット(要る？)、データ返却、終了ログ
            await _transactionManager.Commit(cancellationToken);
            _logger.ServiceGetBattleDataFinished(battleId, nameof(BattleStateResultKind.Success));
            return (BattleStateResultKind.Success, responseData);
            

        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理(取得だからいらないか？)
            _logger.ServiceGetBattleDataFailed(battleId, exception);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    /// <summary>
    /// 戦闘状態の内部DTOをAPIレスポンスデータに変換する。
    /// </summary>
    private static BattleResponseData ToResponseData(BattleStateDto battleState)
    {
        return new BattleResponseData()
        {
            Id = battleState.Id,
            Round = battleState.Round,
            Revision = battleState.Revision,
            Groups = battleState.Groups.Select(group => new GroupData
            {
                Id = group.Id,
                Name = group.Name,
                Status = group.Status
            }).ToArray(),
            Characters = battleState.Characters.Select(character => new CharacterData
            {
                Id = character.Id,
                Name = character.Name,
                GroupId = character.GroupId
            }).ToArray(),
            Effects = battleState.Effects.Select(effect => new EffectResponseData
            {
                Id = effect.Id,
                CasterId = effect.CasterId,
                TargetId = effect.TargetId,
                Name = effect.Name,
                RemainingTurns = effect.RemainingTurns,
                Description = effect.Description
            }).ToArray(),
            FieldEffects = battleState.FieldEffects.Select(effect => new FieldEffectResponseData
            {
                Id = effect.Id,
                CasterId = effect.CasterId,
                Name = effect.Name,
                CenterX = effect.CenterX,
                CenterY = effect.CenterY,
                Radius = effect.Radius,
                RemainingTurns = effect.RemainingTurns,
                Description = effect.Description
            }).ToArray()
        };
    }
}
