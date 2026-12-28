using System.Data;
using System.Text.Json;
using MapleAppInfra.Logging;
using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using MapleBackEnd.Transactions;
using MapleBackEnd.Utils;

namespace MapleBackEnd.Services;

public sealed class BattleService(
    IBattleRepository battleRepository,
    IBattleStateRepository battleStateRepository,
    ICharacterRepository characterRepository,
    IOperationHistoryRepository operationHistoryRepository,
    ITransactionManager transactionManager,
    IMapleLogger<BattleService> logger
) : IBattleService
{
    private readonly IBattleRepository _battleRepository = battleRepository;
    private readonly IBattleStateRepository _battleStateRepository = battleStateRepository;
    private readonly ICharacterRepository _characterRepository = characterRepository;
    private readonly IOperationHistoryRepository _operationHistoryRepository = operationHistoryRepository;
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly IMapleLogger<BattleService> _logger = logger;

    public async Task<(BattleStateResultKind, BattleResponseData?)> GetBattleData(int battleId, GetBattleRequest requestQuery, CancellationToken cancellationToken)
    {
        //0.開始ログ
        _logger.WriteLog(3006, battleId, requestQuery.Revision);

        //1.トランザクション開始(取得なのでSNAPSHOTで)
        await _transactionManager.Begin(IsolationLevel.Snapshot, cancellationToken);

        try
        {  
            //2-1.テーブルのREVISION取得
            int? revisionCurrent = await _battleRepository.GetRevision(battleId, cancellationToken);
            _logger.WriteLog(3007, battleId, requestQuery.Revision, revisionCurrent);

            //2-2.REVISION一致なら、データを返す必要はない
            if (requestQuery.Revision is not null && requestQuery.Revision == revisionCurrent)
            {
                await _transactionManager.Commit(cancellationToken);
                _logger.WriteLog(3009, battleId, nameof(BattleStateResultKind.Unchanged));
                return (BattleStateResultKind.Unchanged, null);
            }
            //2-3.テーブルからREVISION=nullが帰ってきた場合も同様　そんな戦闘はないってこと
            else if(revisionCurrent is null)
            {
                await _transactionManager.Commit(cancellationToken);
                _logger.WriteLog(3009, battleId, nameof(BattleStateResultKind.NotFound));
                return (BattleStateResultKind.NotFound, null);
            }

            //3. 戦闘状態取得
            var battleState = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //4. レスポンスデータへの変換
            _logger.WriteLog(3008, battleId);
            var responseData = ToResponseData(battleState);

            //99.コミット(要る？)、データ返却、終了ログ
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3009, battleId, nameof(BattleStateResultKind.Success));
            return (BattleStateResultKind.Success, responseData);
            

        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理(取得だからいらないか？)
            _logger.WriteLog(exception, 3010, battleId);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    public async Task<IncrementRoundResultKind> AddRound(int battleId, IncrementRoundRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ
        _logger.WriteLog(3017, battleId, request.Revision);

        //1.トランザクション開始(更新なのでREADCOMMITEDで)
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {  
           //2-1.初手にRevision更新
           bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //2-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3018, battleId, nameof(IncrementRoundResultKind.RevisionConflict));
                return IncrementRoundResultKind.RevisionConflict;
            }

            //3.更新前のSNAPSHOT取得
            var snapshotBefore = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //4.行動済みでないグループがいるか確認
            //SNAPSHOTを流用して判定
            if(snapshotBefore.Groups.Any(g => g.Status != (byte)CharacterGroupStatus.DONE))
            {
                //いるなら操作拒否
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3018, battleId, nameof(IncrementRoundResultKind.RoundNotCompleted));
                return IncrementRoundResultKind.RoundNotCompleted;
            }
            
            //5.ラウンド加算
            await _battleRepository.IncrementRound(battleId, cancellationToken);

            //6.全グループを未行動へ
            await _characterRepository.InitStatus(battleId, cancellationToken);

            //7.更新後のSNAPSHOTを取得
            var snapshotAfter = await _battleStateRepository.GetBattleState(battleId, cancellationToken);

            //8.操作履歴登録
            int beforeRound = snapshotBefore.Round;
            int afterRound = snapshotAfter.Round;
            var history = new OperationHistoryDto()
            {
                BattleId = battleId,
                Description = string.Format(ConstantValues.HistoryMessage.ADD_ROUND, beforeRound, afterRound),
                BeforeSnapshot = BattleSnapshotSerializer.Serialize(snapshotBefore),
                AfterSnapshot = BattleSnapshotSerializer.Serialize(snapshotAfter)
            };
            await _operationHistoryRepository.CreateHistory(history, cancellationToken);

            //99.コミット、終了ログ、結果返却
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3019, battleId, snapshotBefore.Round, snapshotAfter.Round, snapshotAfter.Revision);
            return IncrementRoundResultKind.Success;

        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理
            _logger.WriteLog(exception, 3020, battleId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    public async Task<RestoreResultKind> Undo(int battleId, UndoRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ
        _logger.WriteLog(3037, nameof(Undo), battleId, request.Revision);

        //1.トランザクション開始(更新なのでReadCommittedで)
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {  
            //2-1.初手にRevision更新
            bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //2-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3038, nameof(Undo), battleId, nameof(RestoreResultKind.StateConflict));
                return RestoreResultKind.StateConflict;
            }

            //3-1.snapshot取得
            var history = await _operationHistoryRepository.GetHistoryUndo(battleId, cancellationToken);
            //3-2.該当するsnapshotがないなら、やめましょう
            if(history is null)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3038, nameof(Undo), battleId, nameof(RestoreResultKind.InvalidOperation));
                return RestoreResultKind.InvalidOperation;
            }

            //4.デシリアライズ
            var battleState = BattleSnapshotSerializer.Deserialize(history.Value.Snapshot);

            //5.復元
            await _battleStateRepository.RestoreFromSnapShot(battleId, battleState, cancellationToken);

            //6.UNDO後、履歴にマーク
            await _operationHistoryRepository.UpdateIsUndone(history.Value.Id, true, cancellationToken);

            //99.コミット、終了ログ、結果返却
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3039, nameof(Undo), battleId, history.Value.Id);
            return RestoreResultKind.Success;
        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理
            _logger.WriteLog(exception, 3040, nameof(Undo), battleId, request.Revision);
            await _transactionManager.Rollback(CancellationToken.None);
            throw;
        }
    }

    public async Task<RestoreResultKind> Redo(int battleId, RedoRequest request, CancellationToken cancellationToken)
    {
        //0.開始ログ
        _logger.WriteLog(3037, nameof(Redo), battleId, request.Revision);

        //1.トランザクション開始(更新なのでReadCommittedで)
        await _transactionManager.Begin(IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            //2-1.初手にRevision更新
            bool revisionIncremented = await _battleRepository.IncrementRevision(battleId, request.Revision, cancellationToken);

            //2-2.Revision更新ができないのであれば衝突のため操作拒否
            if (!revisionIncremented)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3038, nameof(Redo), battleId, nameof(RestoreResultKind.StateConflict));
                return RestoreResultKind.StateConflict;
            }

            //3-1.snapshot取得
            var history = await _operationHistoryRepository.GetHistoryRedo(battleId, cancellationToken);
            //3-2.復元対象がなければロールバック
            if (history is null)
            {
                await _transactionManager.Rollback(CancellationToken.None);
                _logger.WriteLog(3038, nameof(Redo), battleId, nameof(RestoreResultKind.InvalidOperation));
                return RestoreResultKind.InvalidOperation;
            }

            //4.デシリアライズ
            var battleState = BattleSnapshotSerializer.Deserialize(history.Value.Snapshot);

            //5.復元
            await _battleStateRepository.RestoreFromSnapShot(battleId, battleState, cancellationToken);

            //6.REDO後、履歴の取り消し状態を解除
            await _operationHistoryRepository.UpdateIsUndone(history.Value.Id, false, cancellationToken);

            //99.コミット、終了ログ、結果返却
            await _transactionManager.Commit(cancellationToken);
            _logger.WriteLog(3039, nameof(Redo), battleId, history.Value.Id);
            return RestoreResultKind.Success;
        }
        catch (Exception exception)
        {
            //e1.何かあった場合、ログを出しつつロールバック処理
            _logger.WriteLog(exception, 3040, nameof(Redo), battleId, request.Revision);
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
