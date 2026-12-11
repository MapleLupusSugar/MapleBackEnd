using MapleBackEnd.Models.Responses;
using MapleBackEnd.Repositories;

namespace MapleBackEnd.Services
{
    /// <summary>
    /// MovieDNSサービスクラス
    /// </summary>
    public sealed class MovieDnsService(
        IMovieInfoRepository movieInfoRepository,
        ILogger<MovieDnsService> logger,
        LinkGenerator linkGenerator) : IMovieDnsService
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
            //動画情報取得リポジトリ
            var movieInfo = await _movieInfoRepository.GetMovieFromId(movieId, cancelToken);

            //nullの場合は動画が存在しないとする
            if (movieInfo is null)
            {
                return null;
            }

            //Entity->ResponseDataへ変換
            var responseData = new MovieDnsResponseData()
            {
                Name = movieInfo.Name,
                Author = movieInfo.Author,
                MovieUrl = _linkGenerator.GetPathByName("GetMovieStream", new { id = movieInfo.Id })
                            //リンクが作れなかった場合は例外
                            ?? throw new InvalidOperationException("動画配信先URLの生成に失敗しました。")
            };

            //返却
            return responseData;
        }
    }
}