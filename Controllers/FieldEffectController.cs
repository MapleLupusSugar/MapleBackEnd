using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Services;
using MapleBackEnd.Utils;
using static MapleBackEnd.Constants.ConstantValues;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Controllers;

/// <summary>
/// フィールド効果の付与・剥奪を担当するコントローラクラス。
/// </summary>
[ApiController]
[Route(API_TRPG_FIELD_EFFECTS_ROUTE)]
public sealed class FieldEffectController(
    IFieldEffectService fieldEffectService,
    IResponseFactory responseFactory,
    IMapleLogger<FieldEffectController> logger) : ControllerBase
{
    private readonly IFieldEffectService _fieldEffectService = fieldEffectService;
    private readonly IResponseFactory _responseFactory = responseFactory;
    private readonly IMapleLogger<FieldEffectController> _logger = logger;

    /// <summary>
    /// フィールド効果を付与する。
    /// </summary>
    [HttpPost(Name = RouteName.TRPG_ADD_FIELD_EFFECT)]
    public async Task<IActionResult> AddFieldEffect(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int battleId,
        [FromBody] AddFieldEffectRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ
        _logger.WriteLog(2023, battleId, request.CasterId, request.Revision);

        //C1. サービス呼び出し
        var resultKind = await _fieldEffectService.AddFieldEffect(battleId, request, cancellationToken);

        //C2. サービス実行結果判定
        //C3. レスポンス生成
        IActionResult response;
        switch (resultKind)
        {
            case FieldEffectResultKind.Success:
                response = Ok(_responseFactory.CreateSuccess());
                break;
            case FieldEffectResultKind.StateConflict:
                response = Conflict(_responseFactory.CreateError(Errors.ConflictRevision));
                break;
            default:
                _logger.WriteLog(2025, battleId, request.CasterId, resultKind.ToString());
                throw new InvalidOperationException(ExceptionMessage.FIELD_EFFECT_RESULT_INVALID);
        }

        //C99. 終了ログ・返却
        _logger.WriteLog(2024, battleId, request.CasterId, resultKind.ToString());
        return response;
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
        //C0. 開始ログ
        _logger.WriteLog(2026, battleId, fieldEffectId, request.Revision);

        //C1. サービス呼び出し
        var resultKind = await _fieldEffectService.DeleteFieldEffect(battleId, fieldEffectId, request, cancellationToken);

        //C2. サービス実行結果判定
        //C3. レスポンス生成
        IActionResult response;
        switch (resultKind)
        {
            case FieldEffectResultKind.Success:
                response = Ok(_responseFactory.CreateSuccess());
                break;
            case FieldEffectResultKind.StateConflict:
                response = Conflict(_responseFactory.CreateError(Errors.ConflictRevision));
                break;
            default:
                _logger.WriteLog(2028, battleId, fieldEffectId, resultKind.ToString());
                throw new InvalidOperationException(ExceptionMessage.FIELD_EFFECT_RESULT_INVALID);
        }

        //C99. 終了ログ・返却
        _logger.WriteLog(2027, battleId, fieldEffectId, resultKind.ToString());
        return response;
    }
}
