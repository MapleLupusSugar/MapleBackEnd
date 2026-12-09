using Microsoft.AspNetCore.Mvc;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Models.Requests;

namespace MapleBackEnd.Controllers;

[ApiController]
[Route("[controller]")]
public class MovieDnsController : ControllerBase
{
    [HttpGet]
    public SuccessResponse<MovieDnsResponseData> Get(MovieDnsRequest request)
    {
        throw new NotImplementedException();
    }
}
