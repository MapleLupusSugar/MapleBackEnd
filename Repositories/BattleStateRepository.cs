using MapleBackEnd.Models;
using MapleBackEnd.Models.Dtos;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static MapleBackEnd.Constants.ConstantValues;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Repositories;

/// <summary>
/// 戦闘全体の状態取得およびスナップショットからの復元を担当するリポジトリクラス。
/// </summary>
public sealed class BattleStateRepository(
    AppDbContext dbContext,
    IMapleLogger<BattleStateRepository> logger
) : IBattleStateRepository
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapleLogger<BattleStateRepository> _logger = logger;

    /// <inheritdoc />
    public async Task<BattleStateDto> GetBattleState(
        int battleId,
        CancellationToken cancellationToken)
    {
        _logger.WriteLog(4048, battleId);
        EnsureTransactionActive(battleId);

        // 呼び出し元で存在確認済みの戦闘から、ラウンド数とREVISIONを取得する。
        var battle = await _dbContext.Battles
            .AsNoTracking()
            .Where(entity => entity.Id == battleId)
            .Select(entity => new { entity.Id, entity.Round, entity.Revision })
            .SingleOrDefaultAsync(cancellationToken);

        if (battle is null)
        {
            _logger.WriteLog(4050, battleId);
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

        _logger.WriteLog(4049,
            battleId, state.Revision, groups.Length, characters.Length,
            effects.Length, fieldEffects.Length);

        return state;
    }

    /// <inheritdoc />
    public async Task RestoreFromSnapShot(
        int battleId,
        BattleStateDto snapshot,
        CancellationToken cancellationToken)
    {
        EnsureTransactionActive(battleId);
        if (snapshot.Id != battleId)
        {
            throw new ArgumentException(ExceptionMessage.BATTLE_SNAPSHOT_ID_MISMATCH, nameof(snapshot));
        }

        // 戦闘本体は残し、排他制御に使うREVISIONを巻き戻さない。
        int updated = await _dbContext.Battles
            .Where(battle => battle.Id == battleId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(battle => battle.Round, snapshot.Round),
                cancellationToken);
        if (updated != 1)
        {
            _logger.WriteLog(4050, battleId);
            throw new InvalidOperationException(ExceptionMessage.BATTLE_STATE_NOT_FOUND);
        }

        // 復元前の所属関係で絞り込み、外部キーの参照元から削除する。
        var groups = _dbContext.CharacterGroups.Where(group => group.BattleId == battleId);
        var groupIds = groups.Select(group => group.Id);
        var characters = _dbContext.Characters.Where(character => groupIds.Contains(character.GroupId));
        var characterIds = characters.Select(character => character.Id);

        await _dbContext.Effects
            .Where(effect => characterIds.Contains(effect.TargetId))
            .ExecuteDeleteAsync(cancellationToken);
        await _dbContext.FieldEffects
            .Where(effect => characterIds.Contains(effect.CasterId))
            .ExecuteDeleteAsync(cancellationToken);
        await characters.ExecuteDeleteAsync(cancellationToken);
        await groups.ExecuteDeleteAsync(cancellationToken);

        // 元のIDを明示し、参照先の登録を終えてから子レコードを登録する。
        _dbContext.CharacterGroups.AddRange(snapshot.Groups.Select(group => new CharacterGroup
        {
            Id = group.Id,
            BattleId = battleId,
            Name = group.Name,
            Status = (CharacterGroupStatus)group.Status
        }));
        await _dbContext.SaveChangesAsync(cancellationToken);

        _dbContext.Characters.AddRange(snapshot.Characters.Select(character => new Character
        {
            Id = character.Id,
            Name = character.Name,
            GroupId = character.GroupId
        }));
        await _dbContext.SaveChangesAsync(cancellationToken);

        _dbContext.Effects.AddRange(snapshot.Effects.Select(effect => new Effect
        {
            Id = effect.Id,
            CasterId = effect.CasterId,
            TargetId = effect.TargetId,
            Name = effect.Name,
            RemainingTurns = effect.RemainingTurns,
            Description = effect.Description
        }));
        _dbContext.FieldEffects.AddRange(snapshot.FieldEffects.Select(effect => new FieldEffect
        {
            Id = effect.Id,
            CasterId = effect.CasterId,
            Name = effect.Name,
            CenterX = effect.CenterX,
            CenterY = effect.CenterY,
            Radius = effect.Radius,
            RemainingTurns = effect.RemainingTurns,
            Description = effect.Description
        }));
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// 戦闘状態の取得・復元が呼び出し元のトランザクション内で実行されることを確認する。
    /// 分離レベルおよび戦闘単位の排他制御は呼び出し元が決定する。
    /// </summary>
    private void EnsureTransactionActive(int battleId)
    {
        if (_dbContext.Database.CurrentTransaction is null)
        {
            _logger.WriteLog(4051, battleId);
            throw new InvalidOperationException(ExceptionMessage.BATTLE_STATE_TRANSACTION_REQUIRED);
        }
    }
}
