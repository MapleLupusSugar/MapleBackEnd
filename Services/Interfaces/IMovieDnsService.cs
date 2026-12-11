using MapleBackEnd.Models.Responses;

namespace MapleBackEnd.Services
{
    /// <summary>
    /// MovieDNSサービスインターフェース
    /// </summary>
    public interface IMovieDnsService
    {
        /// <summary>
        /// 動画名、動画投稿者名、動画取得用APIのURLを返す
        /// </summary>
        /// <returns></returns>
        Task<MovieDnsResponseData?> ResolveMovieInfoAsync(Guid movieId, CancellationToken cancelToken);
    }
}