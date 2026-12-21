using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Repositories;

/// <summary>
/// 戦闘全体の状態取得およびスナップショットからの復元を担当するリポジトリクラス。
/// </summary>
public sealed class BattleStateRepository(
    AppDbContext dbContext,
    ILogger<BattleStateRepository> logger
) : IBattleStateRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly ILogger<BattleStateRepository> _logger = logger;

    /// <inheritdoc />
    public async Task<BattleStateDto> GetBattleState(
        int battleId,
        CancellationToken cancellationToken)
    {
        _logger.RepositoryGetBattleStateStarted(battleId);
        EnsureTransactionActive(battleId);

        // 呼び出し元で存在確認済みの戦闘から、ラウンド数とREVISIONを取得する。
        var battle = await _dbContext.Battles
            .AsNoTracking()
            .Where(entity => entity.Id == battleId)
            .Select(entity => new { entity.Id, entity.Round, entity.Revision })
            .SingleOrDefaultAsync(cancellationToken);

        if (battle is null)
        {
            _logger.RepositoryBattleStateMissing(battleId);
            throw new InvalidOperationException(ExceptionMessage.BATTLE_STATE_NOT_FOUND);
        }

        // 所属関係を表すクエリを組み立てる。各テーブルの取得時にDB側で絞り込む。
        var groupsQuery = _dbContext.CharacterGroups
            .AsNoTracking()
            .Where(group => group.BattleId == battleId);
        var groupIds = groupsQuery.Select(group => group.Id);

        var charactersQuery = _dbContext.Characters
            .AsNoTracking()
            .Where(character => groupIds.Contains(character.GroupId));
        var characterIds = charactersQuery.Select(character => character.Id);

        // グループとキャラクタはそれぞれ独立した配列として取得する。
        var groups = await groupsQuery
            .OrderBy(group => group.Id)
            .Select(group => new GroupDto
            {
                Id = group.Id,
                Name = group.Name,
                Status = (byte)group.Status
            })
            .ToArrayAsync(cancellationToken);

        var characters = await charactersQuery
            .OrderBy(character => character.Id)
            .Select(character => new CharacterDto
            {
                Id = character.Id,
                Name = character.Name,
                GroupId = character.GroupId
            })
            .ToArrayAsync(cancellationToken);

        // キャラクタ効果は対象、フィールド効果は術者の所属戦闘から絞り込む。
        var effects = await _dbContext.Effects
            .AsNoTracking()
            .Where(effect => characterIds.Contains(effect.TargetId))
            .OrderBy(effect => effect.Id)
            .Select(effect => new EffectStateDto
            {
                Id = effect.Id,
                CasterId = effect.CasterId,
                TargetId = effect.TargetId,
                Name = effect.Name,
                RemainingTurns = effect.RemainingTurns,
                Description = effect.Description
            })
            .ToArrayAsync(cancellationToken);

        var fieldEffects = await _dbContext.FieldEffects
            .AsNoTracking()
            .Where(effect => characterIds.Contains(effect.CasterId))
            .OrderBy(effect => effect.Id)
            .Select(effect => new FieldEffectStateDto
            {
                Id = effect.Id,
                CasterId = effect.CasterId,
                Name = effect.Name,
                CenterX = effect.CenterX,
                CenterY = effect.CenterY,
                Radius = effect.Radius,
                RemainingTurns = effect.RemainingTurns,
                Description = effect.Description
            })
            .ToArrayAsync(cancellationToken);

        var state = new BattleStateDto
        {
            Id = battle.Id,
            Round = battle.Round,
            Revision = battle.Revision,
            Groups = groups,
            Characters = characters,
            Effects = effects,
            FieldEffects = fieldEffects
        };

        _logger.RepositoryGetBattleStateFinished(
            battleId, state.Revision, groups.Length, characters.Length,
            effects.Length, fieldEffects.Length);

        return state;
    }

    /// <inheritdoc />
    public Task RestoreFromSnapShot()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 複数のSELECTが呼び出し元のトランザクション内で実行されることを確認する。
    /// 分離レベルおよび戦闘単位の排他制御は呼び出し元が決定する。
    /// </summary>
    private void EnsureTransactionActive(int battleId)
    {
        if (_dbContext.Database.CurrentTransaction is null)
        {
            _logger.RepositoryBattleStateTransactionMissing(battleId);
            throw new InvalidOperationException(ExceptionMessage.BATTLE_STATE_TRANSACTION_REQUIRED);
        }
    }
}
