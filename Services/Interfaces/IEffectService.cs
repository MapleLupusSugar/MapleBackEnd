using MapleBackEnd.Models.Requests;

namespace MapleBackEnd.Services;

/// <summary>
/// キャラクタ効果の付与・剥奪の業務処理を担当するサービスインターフェース。
/// </summary>
public interface IEffectService
{
    /// <summary>
    /// 指定した戦闘に属するキャラクタに効果を付与・上書きする。
    /// </summary>
    Task<EffectResultKind> AddEffect(int battleId, AddEffectRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// 指定した戦闘に属するキャラクタ効果を剥奪する。
    /// </summary>
    Task<EffectResultKind> DeleteEffect(int battleId, int effectId, DeleteEffectRequest request, CancellationToken cancellationToken);
}
