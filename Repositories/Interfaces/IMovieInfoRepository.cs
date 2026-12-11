using MapleBackEnd.Models.Entities;

namespace MapleBackEnd.Repositories
{
    /// <summary>
    /// MovieInfoリポジトリインターフェース
    /// </summary>
    public interface IMovieInfoRepository
    {
        /// <summary>
        /// 動画IDに一致する動画Entity返却
        /// </summary>
        Task<MovieInfo?> GetMovieFromId(Guid id, CancellationToken cancelToken);
    }
}