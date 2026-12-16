using MapleBackEnd.Constants;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// キャラクタリポジトリ
    /// </summary>
    public sealed class CharacterRepository(
        AppDbContext dbContext,
        ILogger<CharacterRepository> logger
    ) : ICharacterRepository
    {
        private readonly AppDbContext _dbContext = dbContext;
        private readonly ILogger<CharacterRepository> _logger = logger;

        /// <inheritdoc />
        public async Task<Character?> GetFromId(int id, CancellationToken cancelToken)
        {
            _logger.GetCharacterStarted(id);

            // キャラクタIDで1件検索し、未登録の場合はnullをそのまま呼び出し元へ返す。
            var result = await _dbContext.Characters.AsNoTracking()
                .FirstOrDefaultAsync(record => record.Id == id, cancelToken);

            _logger.GetCharacterFinished(id, result is not null);
            return result;
        }

        /// <inheritdoc />
        public async Task<List<Character>> GetFromGroupId(int groupId, CancellationToken cancelToken)
        {
            _logger.GetCharactersStarted(groupId);

            // 指定グループの全キャラクタをID昇順で取得する。所属者がいない場合は空リストになる。
            var results = await _dbContext.Characters.AsNoTracking()
                .Where(record => record.GroupId == groupId)
                .OrderBy(record => record.Id)
                .ToListAsync(cancelToken);

            _logger.GetCharactersFinished(groupId, results.Count);
            return results;
        }
    }
}
