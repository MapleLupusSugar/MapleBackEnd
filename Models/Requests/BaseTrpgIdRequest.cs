using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MapleBackEnd.Models.Requests;

/// <summary>
/// 操作対象IDとREVISIONを持つTRPG更新系リクエストの共通基底クラス。
/// </summary>
public abstract record BaseTrpgIdRequest : BaseTrpgRequest
{
    /// <summary>
    /// 操作対象の主キー（正の整数）。
    /// </summary>
    [BindRequired]
    [Range(1, int.MaxValue)]
    public required int Id { get; init; }
}
