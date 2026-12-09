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
public class MovieDnsController(IMovieDnsService movieDnsService) : ControllerBase
{
    /// <summary>
    /// MovieDNSAPIの処理ロジック用インターフェース
    /// </summary>
    private readonly IMovieDnsService _movieDnsService = movieDnsService;

    [HttpGet]
    public async Task<IActionResult> Resolve(MovieDnsRequest request)
    {
        throw new NotImplementedException();
    }
}
