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
    ILogger<MovieDnsController> logger) : ControllerBase
{
    /// <summary>
    /// MovieDNSAPIの処理ロジック用インターフェース
    /// </summary>
    private readonly IMovieDnsService _movieDnsService = movieDnsService;

    /// <summary>
    /// GET IDから動画情報を返す
    /// </summary>
    [HttpGet(Name = "GetStreamUrl")]
    public async Task<IActionResult> Resolve([FromQuery] MovieDnsRequest request, CancellationToken cancelToken)
    {
        logger.LogInformation("Resolve 処理開始 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);
        var outcome = "例外終了";
        try
        {
            //C1.リクエスト検証

            //空文字非許容
            if (request.Id == Guid.Empty)
            {
                outcome = "400 INVALID_MOVIE_ID";
                logger.LogWarning("動画IDが空です。 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);
                return BadRequest(new ErrorResponse()
                {
                    TraceId = HttpContext.TraceIdentifier,
                    ErrorCode = "INVALID_MOVIE_ID",
                    ErrorMessage = "動画IDが不正です。"
                });
            }

            logger.LogInformation("動画ID検証成功。 TraceId:{TraceId} MovieId:{MovieId}", HttpContext.TraceIdentifier, request.Id);

            //C2.サービス呼び出し
            var responseData = await _movieDnsService.ResolveMovieInfoAsync(request.Id, cancelToken);

            //C3.サービス処理結果判定
            if (responseData is null)
            {
                outcome = "404 MOVIE_NOT_FOUND";
                return NotFound(new ErrorResponse()
                {
                    TraceId = HttpContext.TraceIdentifier,
                    ErrorCode = "MOVIE_NOT_FOUND",
                    ErrorMessage = "動画が見つかりません。"
                });
            }

            //C4.レスポンス生成
            var responseWrapper = new SuccessResponse<MovieDnsResponseData>()
            {
                TraceId = HttpContext.TraceIdentifier,
                Data = responseData
            };

            //C5.レスポンス返却
            var response = Ok(responseWrapper);
            outcome = "200 OK";
            return response;
        }
        catch (OperationCanceledException) when (cancelToken.IsCancellationRequested)
        {
            outcome = "キャンセル";
            throw;
        }
        finally
        {
            logger.LogInformation("Resolve 処理終了 結果:{Outcome} TraceId:{TraceId} MovieId:{MovieId}", outcome, HttpContext.TraceIdentifier, request.Id);
        }
    }
}
