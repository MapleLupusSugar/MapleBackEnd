using MapleAppInfra.Logging;
using MapleBackEnd.Constants;
using MapleBackEnd.Utils;
using Microsoft.AspNetCore.Mvc;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Controllers
{
    /// <summary>
    /// MovieStreamAPIのコントローラクラス
    /// </summary>
    [ApiController]
    [Route(API_ROUTE + API_MOVIE_STREAM_ENDPOINT)]
    public sealed class MovieStreamController(IMapleLogger<MovieStreamController> logger) : ControllerBase
    {
        private readonly IMapleLogger<MovieStreamController> _logger = logger;

        [HttpGet(API_ID_ROUTE, Name = RouteName.GET_MOVIE_STREAM)]
        public IActionResult Foobar([FromRoute] Guid id)
        {
            _logger.WriteLog(2006);
            var response = Ok();
            _logger.WriteLog(2007);
            return response;
        }
    }
}