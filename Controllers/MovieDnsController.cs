using Microsoft.AspNetCore.Mvc;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Services;

namespace MapleBackEnd.Controllers;

/// <summary>
/// MovieDNSAPIのコントローラクラス
/// </summary>
[ApiController]
[Route("[controller]")]
public class MovieDnsController(
    IMovieDnsService movieDnsService) : ControllerBase
{
    /// <summary>
    /// MovieDNSAPIの処理ロジック用インターフェース
    /// </summary>
    private readonly IMovieDnsService _movieDnsService = movieDnsService;

    /// <summary>
    /// GET IDから動画情報を返す
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Resolve(MovieDnsRequest request)
    {
        //C1.リクエスト検証

        //C2.サービス呼び出し

        //C3.サービス処理結果判定

        //C4.レスポンス生成

        //C5.レスポンス返却
        return Ok();
    }
}
