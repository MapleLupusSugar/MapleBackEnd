using Microsoft.AspNetCore.Mvc;

namespace MapleBackEnd.Controllers
{
    /// <summary>
    /// MovieStreamAPIのコントローラクラス
    /// </summary>
    [ApiController]
    [Route("api/stream")]
    public sealed class MovieStreamController : ControllerBase
    {
        [HttpGet("{id}", Name = "GetMovieStream")]
        public IActionResult Foobar()
        {
            return Ok();
        }
    }
}