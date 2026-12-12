using Microsoft.AspNetCore.Mvc;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Services;
using MapleBackEnd.Constants;

namespace MapleBackEnd.Controllers;

/// <summary>
/// MovieDNSAPIのコントローラクラス
/// </summary>
[ApiController]
[Route("api/movie-dns")]
public sealed class MovieDnsController(
    IMovieDnsService movieDnsService,
    ResponseFactory responseFactory,
    ILogger<MovieDnsController> logger) : ControllerBase
{
    /// <summary>
    /// MovieDNSAPIの処理ロジック用インターフェース
    /// </summary>
    private readonly IMovieDnsService _movieDnsService = movieDnsService;

    //レスポンスファクトリ
    private readonly ResponseFactory _responseFactory = responseFactory;

    // ロガー
    private readonly ILogger<MovieDnsController> _logger = logger;

    /// <summary>
    /// GET IDから動画情報を返す
    /// </summary>
    [HttpGet(Name = "GetStreamUrl")]
    public async Task<IActionResult> Resolve([FromQuery] MovieDnsRequest request, CancellationToken cancelToken)
    {
        //メソッド開始ログ
        _logger.ControllerResolveStarted(request.Id);

            //C1.リクエスト検証

            //空文字非許容
            if (request.Id == Guid.Empty)
            {
                _logger.ControllerResolveEmptyId();
                return BadRequest(_responseFactory.CreateError("INVALID_MOVIE_ID", "動画IDが不正です。"));
            }

            _logger.ControllerResolveValidId();

            //C2.サービス呼び出し
            var responseData = await _movieDnsService.ResolveMovieInfoAsync(request.Id, cancelToken);

            //C3.サービス処理結果判定
            if (responseData is null)
            {
                _logger.ControllerResolveNoMovie();
                return NotFound(_responseFactory.CreateError("MOVIE_NOT_FOUND", "動画が見つかりません。"));
            }

            //C4.レスポンス生成
            var responseWrapper = _responseFactory.CreateSuccess(responseData);

            //C5.レスポンス返却
            var response = Ok(responseWrapper);

            //終了ログ
            _logger.ControllerResolveFinished();
            return response;
    }
}
