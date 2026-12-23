using MapleBackEnd.Models.Requests;

namespace MapleBackEnd.Services;

/// <summary>
/// フィールド効果の付与・剥奪の業務処理を担当するサービスインターフェース。
/// </summary>
public interface IFieldEffectService
{
    /// <summary>
    /// 指定した戦闘にフィールド効果を付与する。
    /// </summary>
    Task<FieldEffectResultKind> AddFieldEffect(int battleId, AddFieldEffectRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// 指定した戦闘からフィールド効果を剥奪する。
    /// </summary>
    Task<FieldEffectResultKind> DeleteFieldEffect(int battleId, int fieldEffectId, DeleteFieldEffectRequest request, CancellationToken cancellationToken);
}
