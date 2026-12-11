using System.ComponentModel.DataAnnotations;

namespace MapleBackEnd.Models.Requests;

public record MovieDnsRequest : BaseRequest
{
    /// <summary>
    /// 動画ID
    /// </summary>
    [Required]
    public required Guid Id {get; init;}
}