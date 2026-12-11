using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// MovieInfoリポジトリクラス
    /// </summary>
    public sealed class MovieInfoRepository(
        AppDbContext dbContext,
        ILogger<MovieInfoRepository> logger
    ) : IMovieInfoRepository
    {
        /// <summary>
        /// DBコンテキスト
        /// </summary>
        private readonly AppDbContext _dbContext = dbContext;

        // ロガー
        private readonly ILogger<MovieInfoRepository> _logger = logger;

        /// <summary>
        /// 動画IDに一致する動画Entity返却
        /// </summary>
        public async Task<MovieInfo?> GetMovieFromId(Guid id, CancellationToken cancelToken)
        {
            //テーブル取得 追跡無効でOK
            var table = _dbContext.MovieInfos.AsNoTracking();
            
            //ID完全一致動画を取得　1件のみ
            var movieInfo = await table.FirstOrDefaultAsync(record => record.Id == id, cancellationToken: cancelToken);

            //取得できなかったらnullになる
            //返却
            return movieInfo;
        }
    }
}