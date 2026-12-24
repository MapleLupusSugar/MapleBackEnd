using MapleBackEnd.Constants;
using MapleBackEnd.Utils;
using MapleBackEnd.Models;
using MapleBackEnd.Models.Entities;
using Microsoft.EntityFrameworkCore;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// MovieInfoリポジトリクラス
    /// </summary>
    public sealed class MovieInfoRepository(
        AppDbContext dbContext,
        IMapleLogger<MovieInfoRepository> logger
    ) : IMovieInfoRepository
    {
        /// <summary>
        /// DBコンテキスト
        /// </summary>
        private readonly AppDbContext _dbContext = dbContext;

        /// <summary>
        /// ロガー
        /// </summary>
        private readonly IMapleLogger<MovieInfoRepository> _logger = logger;

        /// <summary>
        /// 動画IDに一致する動画Entity返却
        /// </summary>
        public async Task<MovieInfo?> GetMovieFromId(Guid id, CancellationToken cancelToken)
        {
            _logger.WriteLog(4001, id);

            //テーブル取得 追跡無効でOK
            var table = _dbContext.MovieInfos.AsNoTracking();

            //ID完全一致動画を取得　1件のみ
            var movieInfo = await table.FirstOrDefaultAsync(record => record.Id == id, cancellationToken: cancelToken);

            _logger.WriteLog(4002, id, movieInfo is not null);
            return movieInfo;
        }
    }
}