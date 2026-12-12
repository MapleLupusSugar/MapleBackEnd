using MapleBackEnd.Constants;
using Microsoft.AspNetCore.Mvc;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Controllers
{
    /// <summary>
    /// MovieStreamAPIのコントローラクラス
    /// </summary>
    [ApiController]
    [Route(ConstantValues.API_ROUTE + ConstantValues.API_MOVIE_STREAM_ENDPOINT)]
    public sealed class MovieStreamController(ILogger<MovieStreamController> logger) : ControllerBase
    {
        [HttpGet(Name = ActionName.GET_MOVIE_STREAM)]
        public IActionResult Foobar()
        {
            return Ok();
        }
    }
}