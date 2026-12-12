using MapleBackEnd.Constants;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;

namespace MapleBackEnd.Services
{
    /// <summary>
    /// MovieDNSサービスクラス
    /// </summary>
    public sealed class MovieDnsService(
        IMovieInfoRepository movieInfoRepository,
        LinkGenerator linkGenerator,
        ILogger<MovieDnsService> logger) : IMovieDnsService
    {
        /// <summary>
        /// MovieInfoリポジトリ
        /// </summary>
        private readonly IMovieInfoRepository _movieInfoRepository = movieInfoRepository;

        // ロガー
        private readonly ILogger<MovieDnsService> _logger = logger;

        /// <summary>
        /// URLリンク生成用クラス
        /// </summary>
        private readonly LinkGenerator _linkGenerator = linkGenerator;

        /// <summary>
        /// 動画名、動画投稿者名、動画取得用APIのURLを返す
        /// </summary>
        /// <returns></returns>
        public async Task<MovieDnsResponseData?> ResolveMovieInfoAsync(Guid movieId, CancellationToken cancelToken)
        {
            _logger.ServiceResolveStarted(movieId);

            //動画情報取得リポジトリからIdで動画情報取得
            var movieInfo = await _movieInfoRepository.GetMovieFromId(movieId, cancelToken);

            //nullの場合は動画が存在しないとする
            if (movieInfo is null)
            {
                return null;
            }

            _logger.ServiceResolveMakeUrl(movieId);
            var movieUrl = _linkGenerator.GetPathByName("GetMovieStream", new { id = movieInfo.Id });
            if (movieUrl is null)
            {
                _logger.ServiceResolveUrlFail();
                throw new InvalidOperationException("動画配信先URLの生成に失敗しました。");
            }

            //Entity->ResponseDataへ変換
            var responseData = new MovieDnsResponseData()
            {
                Name = movieInfo.Name,
                Author = movieInfo.Author,
                MovieUrl = movieUrl
            };

            //返却
            _logger.ServiceResolveFinished();
            return responseData;
        }
    }
}