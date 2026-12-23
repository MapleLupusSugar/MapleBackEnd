using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Services;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Controllers;

/// <summary>
/// フィールド効果の生成・剥奪を担当するコントローラクラス。
/// </summary>
// Serviceの実装が完了するまでAPIとして公開しない。
[NonController]
[ApiController]
[Route(API_TRPG_FIELD_EFFECTS_ROUTE)]
public sealed class FieldEffectController(
    IFieldEffectService fieldEffectService,
    IResponseFactory responseFactory,
    ILogger<FieldEffectController> logger) : ControllerBase
{
    private readonly IFieldEffectService _fieldEffectService = fieldEffectService;
    private readonly IResponseFactory _responseFactory = responseFactory;
    private readonly ILogger<FieldEffectController> _logger = logger;

    /// <summary>
    /// フィールド効果を生成する。
    /// </summary>
    [HttpPost(Name = RouteName.TRPG_ADD_FIELD_EFFECT)]
    public async Task<IActionResult> AddFieldEffect(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int battleId,
        [FromBody] AddFieldEffectRequest request,
        CancellationToken cancellationToken)
    {
        var resultKind = await _fieldEffectService.AddFieldEffect(battleId, request, cancellationToken);
        return CreateResult(resultKind);
    }

    /// <summary>
    /// 指定したフィールド効果を剥奪する。
    /// </summary>
    [HttpDelete(API_TRPG_FIELD_EFFECT_ID_ROUTE, Name = RouteName.TRPG_DELETE_FIELD_EFFECT)]
    public async Task<IActionResult> DeleteFieldEffect(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int battleId,
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int fieldEffectId,
        [FromQuery] DeleteFieldEffectRequest request,
        CancellationToken cancellationToken)
    {
        var resultKind = await _fieldEffectService.DeleteFieldEffect(battleId, fieldEffectId, request, cancellationToken);
        return CreateResult(resultKind);
    }

    private IActionResult CreateResult(FieldEffectResultKind resultKind)
    {
        return resultKind switch
        {
            FieldEffectResultKind.Success => Ok(_responseFactory.CreateSuccess()),
            FieldEffectResultKind.StateConflict => Conflict(_responseFactory.CreateError(Errors.ConflictRevision)),
            _ => throw new ArgumentOutOfRangeException(nameof(resultKind), resultKind, null)
        };
    }
}
