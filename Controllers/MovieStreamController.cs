using MapleBackEnd.Constants;
using Microsoft.AspNetCore.Mvc;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Controllers
{
    /// <summary>
    /// MovieStreamAPIのコントローラクラス
    /// </summary>
    [ApiController]
    [Route(API_ROUTE + API_MOVIE_STREAM_ENDPOINT)]
    public sealed class MovieStreamController(ILogger<MovieStreamController> logger) : ControllerBase
    {
        private readonly ILogger<MovieStreamController> _logger = logger;

        [HttpGet(API_ID_ROUTE, Name = RouteName.GET_MOVIE_STREAM)]
        public IActionResult Foobar([FromRoute] Guid id)
        {
            _logger.ControllerStreamStarted();
            var response = Ok();
            _logger.ControllerStreamFinished();
            return response;
        }
    }
}