using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// MovieInfoリポジトリクラス
    /// </summary>
    public sealed class MovieInfoRepository(
        AppDbContext dbContext
    ) : IMovieInfoRepository
    {
        /// <summary>
        /// DBコンテキスト
        /// </summary>
        private readonly AppDbContext _dbContext = dbContext;

        /// <summary>
        /// 動画IDに一致する動画Entity返却
        /// </summary>
        public async Task<MovieInfo?> GetMovieFromId(Guid id, CancellationToken cancelToken)
        {
            
        }
    }
}