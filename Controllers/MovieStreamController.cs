using Microsoft.AspNetCore.Mvc;

namespace MapleBackEnd.Controllers
{
    /// <summary>
    /// MovieStreamAPIのコントローラクラス
    /// </summary>
    [ApiController]
    [Route("api/stream")]
    public sealed class MovieStreamController(ILogger<MovieStreamController> logger) : ControllerBase
    {
        [HttpGet(Name = "GetMovieStream")]
        public IActionResult Foobar()
        {
            logger.LogInformation("Foobar 処理開始 TraceId:{TraceId}", HttpContext.TraceIdentifier);
            var outcome = "例外終了";
            try
            {
                var response = Ok();
                outcome = "200 OK";
                return response;
            }
            finally
            {
                logger.LogInformation("Foobar 処理終了 結果:{Outcome} TraceId:{TraceId}", outcome, HttpContext.TraceIdentifier);
            }
        }
    }
}