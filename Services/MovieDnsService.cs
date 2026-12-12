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
            try
            {
                //動画情報取得リポジトリからIdで動画情報取得
                _logger.LogInformation("ResolveMovieInfoAsync 処理開始 MovieId:{MovieId}", movieId);
                var movieInfo = await _movieInfoRepository.GetMovieFromId(movieId, cancelToken);

                //nullの場合は動画が存在しないとする
                if (movieInfo is null)
                {
                    return null;
                }

                _logger.LogInformation("動画取得成功。配信先URLを生成します。 MovieId:{MovieId}", movieId);
                var movieUrl = _linkGenerator.GetPathByName("GetMovieStream", new { id = movieInfo.Id });
                if (movieUrl is null)
                {
                    _logger.LogError("動画配信先URLの生成に失敗しました。MovieId:{MovieId}", movieId);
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

                return responseData;
            }
            finally
            {
                _logger.LogInformation("ResolveMovieInfoAsync 処理終了 結果: MovieId:{MovieId}", movieId);
            }
        }
    }
}