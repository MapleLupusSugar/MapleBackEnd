using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using MapleBackEnd.Constants;
using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;
using MapleBackEnd.Services;
using static MapleBackEnd.Constants.ConstantValues;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MapleBackEnd.Controllers;

/// <summary>
/// 戦闘状態取得・ラウンド進行・Undo・Redoを担当するコントローラクラス。
/// </summary>
[ApiController]
[Route(API_TRPG_BATTLES_ROUTE)]
public sealed class BattleController(
    IBattleService battleService,
    IResponseFactory responseFactory,
    ILogger<BattleController> logger) : ControllerBase
{
    private readonly IBattleService _battleService = battleService;
    private readonly IResponseFactory _responseFactory = responseFactory;
    private readonly ILogger<BattleController> _logger = logger;

    /// <summary>
    /// 指定した戦闘の現在状態を一括取得する。
    /// Revisionが一致する場合は本文なしで応答する。
    /// </summary>
    [HttpGet(API_ID_ROUTE, Name = RouteName.TRPG_GET_BATTLE_STATE)]
    //キャッシュは持たない　古い情報が返ってしまう
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetBattleState(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int id,
        [FromQuery] GetBattleRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ
        _logger.ControllerGetBattleStateStarted(id, request.Revision);

        //C1. サービス呼び出し
        var (resultKind, responseData) = await _battleService.GetBattleData(id, request, cancellationToken);

        //C2. サービス実行結果判定
        //C3. レスポンス生成
        IActionResult response;

        if (resultKind == BattleStateResultKind.Unchanged)
        {
            response = NoContent();
        }
        else if (resultKind == BattleStateResultKind.NotFound)
        {
            response = NotFound(_responseFactory.CreateError(Errors.BattleNotFound));
        }
        else if (resultKind == BattleStateResultKind.Success && responseData is not null)
        {
            response = Ok(_responseFactory.CreateSuccess(responseData));
        }
        else
        {
            _logger.ControllerGetBattleStateInvalidResult(id, resultKind.ToString(), responseData is not null);
            throw new InvalidOperationException(ExceptionMessage.BATTLE_STATE_RESULT_INVALID);
        }

        //C99. 終了ログ・返却
        _logger.ControllerGetBattleStateFinished(id, resultKind.ToString());
        return response;
    }

    /// <summary>
    /// ラウンドを進める。
    /// </summary>
    [HttpPatch(API_TRPG_ROUND_ROUTE, Name = RouteName.TRPG_INCREMENT_ROUND)]
    public async Task<IActionResult> IncrementRound(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int id,
        [FromBody] IncrementRoundRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ

        //C1. サービス呼び出し
        var resultKind = await _battleService.AddRound(id, request, cancellationToken);

        //C2. サービス実行結果判定とレスポンス生成
        IActionResult response;

        switch (resultKind)
        {
            case IncrementRoundResultKind.RoundNotCompleted:
                response = BadRequest(_responseFactory.CreateError(Errors.RoundNotCompleted));
                break;
            case IncrementRoundResultKind.RevisionConflict:
                response = Conflict(_responseFactory.CreateError(Errors.ConflictRevision));
                break;
            default:
            response = Ok(_responseFactory.CreateSuccess());
                break;
        }

        //C99. 終了ログ・返却
        return response;
    }

    /// <summary>
    /// 直前の取り消し可能な操作をUndoする。
    /// </summary>
    [HttpPost(API_TRPG_UNDO_ROUTE, Name = RouteName.TRPG_UNDO)]
    public async Task<IActionResult> Undo(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int id,
        [FromBody] UndoRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ

        //C1. サービス呼び出し
        var responseData = await _battleService.Undo(id, request, cancellationToken);
        
        //C2. サービス実行結果判定とレスポンス生成

        //C99. 終了ログ・返却
        throw new NotImplementedException();
    }

    /// <summary>
    /// 再適用可能な操作をRedoする。
    /// </summary>
    [HttpPost(API_TRPG_REDO_ROUTE, Name = RouteName.TRPG_REDO)]
    public async Task<IActionResult> Redo(
        [FromRoute, BindRequired, Range(1, int.MaxValue)] int id,
        [FromBody] RedoRequest request,
        CancellationToken cancellationToken)
    {
        //C0. 開始ログ

        //C1. サービス呼び出し
        var responseData = await _battleService.Redo(id, request, cancellationToken);
        
        //C2. サービス実行結果判定とレスポンス生成

        //C99. 終了ログ・返却
        throw new NotImplementedException();
    }
}
