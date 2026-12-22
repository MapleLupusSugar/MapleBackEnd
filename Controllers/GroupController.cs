using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Services;
using static MapleBackEnd.Constants.ConstantValues;

namespace MapleBackEnd.Controllers;

/// <summary>
/// キャラクタグループの手番操作を担当するコントローラクラス。
/// </summary>
// Serviceの実装・DI登録が完了するまでAPIとして公開しない。
[NonController]
[ApiController]
[Route(API_TRPG_GROUPS_ROUTE)]
public sealed class GroupController(
    IGroupService groupService,
    IResponseFactory responseFactory,
    ILogger<GroupController> logger) : ControllerBase
{
    private readonly IGroupService _groupService = groupService;
    private readonly IResponseFactory _responseFactory = responseFactory;
    private readonly ILogger<GroupController> _logger = logger;

    /// <summary>
    /// グループの手番を開始・終了する。
    /// </summary>
    [HttpPatch(API_TRPG_GROUP_STATUS_ROUTE, Name = RouteName.TRPG_TRANSIT_STATUS)]
    public async Task<IActionResult> TransitStatus(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int battleId,
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int groupId,
        [FromBody] TransitStatusRequest request,
        CancellationToken cancellationToken)
    {
        //0.開始ログ
        //TODO:ログ

        //1.サービス呼び出し
        _ = await _groupService.TransitStatus(battleId, groupId, request, cancellationToken);

        //2.結果判定とレスポンスデータ生成

        //99.終了ログ、レスポンス返却
        //TODO: ログ
        throw new NotImplementedException();
    }
}
