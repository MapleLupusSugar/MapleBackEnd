using MapleBackEnd.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Services;
using static MapleBackEnd.Constants.ConstantValues;
using MapleBackEnd.Constants;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Controllers;

/// <summary>
/// キャラクタグループの手番操作を担当するコントローラクラス。
/// </summary>
// Serviceの実装・DI登録が完了するまでAPIとして公開しない。
[ApiController]
[Route(API_TRPG_GROUPS_ROUTE)]
public sealed class GroupController(
    IGroupService groupService,
    IResponseFactory responseFactory,
    IMapleLogger<GroupController> logger) : ControllerBase
{
    private readonly IGroupService _groupService = groupService;
    private readonly IResponseFactory _responseFactory = responseFactory;
    private readonly IMapleLogger<GroupController> _logger = logger;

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
        _logger.WriteLog(2011, battleId, groupId, request.Revision);

        //1.サービス呼び出し
        var resultKind = await _groupService.TransitStatus(battleId, groupId, request, cancellationToken);

        //2.結果判定とレスポンスデータ生成
        IActionResult response;
        switch (resultKind)
        {
            case TransitStatusResultKind.InvalidTransition:
                response = BadRequest(_responseFactory.CreateError(Errors.InvalidTransition));
                break;
            case TransitStatusResultKind.StateConflict:
                response = Conflict(_responseFactory.CreateError(Errors.ConflictRevision));
                break;
            case TransitStatusResultKind.Success:
                response = Ok(_responseFactory.CreateSuccess());
                break;
            default:
                _logger.WriteLog(2013, battleId, groupId, resultKind.ToString());
                throw new InvalidOperationException(ExceptionMessage.TRANSIT_STATUS_RESULT_INVALID);
        }

        //99.終了ログ、レスポンス返却
        _logger.WriteLog(2012, battleId, groupId, resultKind.ToString());
        return response;
    }
}
