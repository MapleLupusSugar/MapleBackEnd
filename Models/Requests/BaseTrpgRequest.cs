using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MapleBackEnd.Models.Requests;

/// <summary>
/// TRPGの更新系リクエストの共通基底クラス。
/// </summary>
public abstract record BaseTrpgRequest : BaseRequest
{
    /// <summary>
    /// クライアントが最後に取得した戦闘状態のREVISION（0以上）。
    /// </summary>
    [BindRequired]
    [Range(0, int.MaxValue)]
    public required int Revision { get; init; }
}
