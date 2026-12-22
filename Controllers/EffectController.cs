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
    public async Task<IActionResult> AddEffect(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int battleId,
        [FromBody] AddEffectRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ

        //C1. サービス呼び出し
        var responseData = await _effectService.AddEffect(battleId, request, cancellationToken);

        //C2. サービス実行結果判定


        //C3. レスポンス生成
        var response = Ok(_responseFactory.CreateSuccess(responseData));

        //C99. 終了ログ・返却
        return response;

    }

    /// <summary>
    /// 指定したキャラクタ効果を剥奪する。
    /// </summary>
    [HttpDelete(API_TRPG_EFFECT_ID_ROUTE, Name = RouteName.TRPG_DELETE_EFFECT)]
    public async Task<IActionResult> DeleteEffect(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int battleId,
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int effectId,
        [FromQuery] DeleteEffectRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ

        //C1. サービス呼び出し
        var responseData = await _effectService.DeleteEffect(battleId, effectId, request, cancellationToken);

        //C2. サービス実行結果判定

        //C3. レスポンス生成
        var response = Ok(_responseFactory.CreateSuccess(responseData));

        //C99. 終了ログ・返却
        return response;
    }
}
