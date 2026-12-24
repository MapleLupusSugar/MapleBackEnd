using MapleBackEnd.Constants;
using MapleBackEnd.Utils;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;
using static MapleBackEnd.Constants.ConstantValues;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Services
{
    /// <summary>
    /// MovieDNSサービスクラス
    /// </summary>
    public sealed class MovieDnsService(
        IMovieInfoRepository movieInfoRepository,
        LinkGenerator linkGenerator,
        IMapleLogger<MovieDnsService> logger) : IMovieDnsService
    {
        /// <summary>
        /// MovieInfoリポジトリ
        /// </summary>
        private readonly IMovieInfoRepository _movieInfoRepository = movieInfoRepository;

        // ロガー
        private readonly IMapleLogger<MovieDnsService> _logger = logger;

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
            _logger.WriteLog(3001, movieId);

            //動画情報取得リポジトリからIdで動画情報取得
            var movieInfo = await _movieInfoRepository.GetMovieFromId(movieId, cancelToken);

            //nullの場合は動画が存在しないとする
            if (movieInfo is null)
            {
                _logger.WriteLog(3005, movieId);
                return null;
            }

            _logger.WriteLog(3002, movieId);
            var movieUrl = _linkGenerator.GetPathByName(RouteName.GET_MOVIE_STREAM, new { id = movieInfo.Id });
            if (movieUrl is null)
            {
                _logger.WriteLog(3003, movieInfo.Id);
                throw new InvalidOperationException(ExceptionMessage.CANT_MAKE_MOVIE_URL);
            }

            //Entity->ResponseDataへ変換
            var responseData = new MovieDnsResponseData()
            {
                Name = movieInfo.Name,
                Author = movieInfo.Author,
                MovieUrl = movieUrl
            };

            //返却
            _logger.WriteLog(3004);
            return responseData;
        }
    }
}