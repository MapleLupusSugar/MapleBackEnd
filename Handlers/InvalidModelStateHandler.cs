using MapleBackEnd.Constants;
using MapleBackEnd.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using MapleAppInfra.Logging;

namespace MapleBackEnd.Handlers;

/// <summary>
/// ModelStateが不正なリクエストに対する共通ハンドラクラス。
/// </summary>
public sealed class InvalidModelStateHandler
{
    /// <summary>
    /// インスタンス化禁止
    /// </summary>
    private InvalidModelStateHandler(){}

    /// <summary>
    /// 不正リクエストのログを出力し、共通エラーレスポンスを返却する。
    /// </summary>
    /// <param name="context">アクションコンテキスト</param>
    /// <returns>HTTP 400のエラーレスポンス</returns>
    public static IActionResult Handle(ActionContext context)
    {
        var services = context.HttpContext.RequestServices;
        var factory = services.GetRequiredService<IResponseFactory>();
        var logger = services.GetRequiredService<IMapleLogger<InvalidModelStateHandler>>();

        logger.WriteLog(1003, context.ActionDescriptor.DisplayName);

        return new BadRequestObjectResult(factory.CreateError(Errors.InvalidRequest));
    }
}
