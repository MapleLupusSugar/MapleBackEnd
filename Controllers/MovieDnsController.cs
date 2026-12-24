using Microsoft.AspNetCore.Mvc;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Services;
using MapleBackEnd.Constants;
using MapleBackEnd.Utils;
using static MapleBackEnd.Constants.ConstantValues;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Controllers;

/// <summary>
/// MovieDNSAPIのコントローラクラス
/// </summary>
[ApiController]
[Route(ConstantValues.API_ROUTE + ConstantValues.API_MOVIE_DNS_ENDPOINT)]
public sealed class MovieDnsController(
    IMovieDnsService movieDnsService,
    IResponseFactory responseFactory,
    IMapleLogger<MovieDnsController> logger) : ControllerBase
{
    /// <summary>
    /// MovieDNSAPIの処理ロジック用インターフェース
    /// </summary>
    private readonly IMovieDnsService _movieDnsService = movieDnsService;

    //レスポンスファクトリ
    private readonly IResponseFactory _responseFactory = responseFactory;

    // ロガー
    private readonly IMapleLogger<MovieDnsController> _logger = logger;

    /// <summary>
    /// GET IDから動画情報を返す
    /// </summary>
    [HttpGet(API_ID_ROUTE, Name = RouteName.GET_STREAM_URL)]
    public async Task<IActionResult> Resolve([FromRoute] MovieDnsRequest request, CancellationToken cancelToken)
    {
        //メソッド開始ログ
        _logger.WriteLog(2001, request.Id);

            //C1.リクエスト検証

            //全0のGUID非許容
            if (request.Id == Guid.Empty)
            {
                _logger.WriteLog(2002);
                var errorResponse = BadRequest(_responseFactory.CreateError(Errors.InvalidMovieId));
                _logger.WriteLog(2005);
                return errorResponse;
            }

            _logger.WriteLog(2003);

            //C2.サービス呼び出し
            var responseData = await _movieDnsService.ResolveMovieInfoAsync(request.Id, cancelToken);

            //C3.サービス処理結果判定
            if (responseData is null)
            {
                _logger.WriteLog(2004);
                var errorResponse = NotFound(_responseFactory.CreateError(Errors.MovieNotFound));
                _logger.WriteLog(2005);
                return errorResponse;
            }

            //C4.レスポンス生成
            var responseWrapper = _responseFactory.CreateSuccess(responseData);

            //C5.レスポンス返却
            var response = Ok(responseWrapper);

            //終了ログ
            _logger.WriteLog(2005);
            return response;
    }
}
