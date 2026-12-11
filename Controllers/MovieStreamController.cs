using Microsoft.AspNetCore.Mvc;

namespace MapleBackEnd.Controllers
{
    /// <summary>
    /// MovieStreamAPIのコントローラクラス
    /// </summary>
    [ApiController]
    [Route("api/stream", Name = "MovieStream")]
    public sealed class MovieStreamController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult Foobar()
        {
            return Ok();
        }
    }
}