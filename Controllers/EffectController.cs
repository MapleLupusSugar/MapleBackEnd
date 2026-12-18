using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Services;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Controllers;

/// <summary>
/// キャラクタ効果の付与・剥奪を担当するコントローラクラス。
/// </summary>
// Serviceの実装・DI登録が完了するまでAPIとして公開しない。
[NonController]
[ApiController]
[Route(API_TRPG_EFFECTS_ROUTE)]
public sealed class EffectController(
    IEffectService effectService,
    IResponseFactory responseFactory,
    ILogger<EffectController> logger) : ControllerBase
{
    private readonly IEffectService _effectService = effectService;
    private readonly IResponseFactory _responseFactory = responseFactory;
    private readonly ILogger<EffectController> _logger = logger;

    /// <summary>
    /// キャラクタ効果を付与・上書きする。
    /// </summary>
    [HttpPut(Name = RouteName.TRPG_ADD_EFFECT)]
    public Task<IActionResult> AddEffect(
        [FromBody] AddEffectRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// 指定したキャラクタ効果を剥奪する。
    /// </summary>
    [HttpDelete(Name = RouteName.TRPG_DELETE_EFFECT)]
    public Task<IActionResult> DeleteEffect(
        [FromQuery, BindRequired, Range(1, int.MaxValue)] int id,
        [FromQuery] DeleteEffectRequest request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
