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
    IMovieDnsService movieDnsService) : ControllerBase
{
    /// <summary>
    /// MovieDNSAPIの処理ロジック用インターフェース
    /// </summary>
    private readonly IMovieDnsService _movieDnsService = movieDnsService;

    /// <summary>
    /// GET IDから動画情報を返す
    /// </summary>
    [HttpGet("{id}", Name = "GetStreamUrl")]
    public async Task<IActionResult> Resolve([FromRoute] MovieDnsRequest request, CancellationToken cancelToken)
    {
        try
        {
            //C1.リクエスト検証

            //空文字非許容
            if (request.Id == Guid.Empty)
            {
                return BadRequest(new ErrorResponse()
                {
                    TraceId = HttpContext.TraceIdentifier,
                    ErrorCode = "INVALID_MOVIE_ID",
                    ErrorMessage = "動画IDが不正です。"
                });
            }

            //C2.サービス呼び出し
            var responseData = await _movieDnsService.ResolveMovieInfoAsync(request.Id, cancelToken);

            //C3.サービス処理結果判定
            if (responseData is null)
            {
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
            return Ok(responseWrapper);
        }
        //中断されたとき...
        catch (OperationCanceledException) when (cancelToken.IsCancellationRequested)
        {
            throw;
        }
        //何かしらのサーバ例外
        catch
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new ErrorResponse()
                {
                    TraceId = HttpContext.TraceIdentifier,
                    ErrorCode = "SERVER_ERROR",
                    ErrorMessage = "サーバ内部でエラーが発生しました。"
                });
        }
    }
}
