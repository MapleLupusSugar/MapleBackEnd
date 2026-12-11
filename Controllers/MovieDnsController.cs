using Microsoft.AspNetCore.Mvc;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Services;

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
        _logger.LogInformation("Resolve 処理開始 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);

        try
        {
            //C1.リクエスト検証

            //空文字非許容
            if (request.Id == Guid.Empty)
            {
                _logger.LogWarning("動画IDが空です。 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);
                return BadRequest(_responseFactory.CreateError("INVALID_MOVIE_ID", "動画IDが不正です。"));
            }

            _logger.LogInformation("動画ID検証成功。 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);

            //C2.サービス呼び出し
            var responseData = await _movieDnsService.ResolveMovieInfoAsync(request.Id, cancelToken);

            //C3.サービス処理結果判定
            if (responseData is null)
            {
                _logger.LogWarning("動画が見つかりません。 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);
                return NotFound(_responseFactory.CreateError("MOVIE_NOT_FOUND", "動画が見つかりません。"));
            }

            //C4.レスポンス生成
            var responseWrapper = _responseFactory.CreateSuccess(responseData);

            //C5.レスポンス返却
            var response = Ok(responseWrapper);
            return response;
        }
        finally
        {
            _logger.LogInformation("Resolve 処理終了 結果: TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);
        }
    }
}
