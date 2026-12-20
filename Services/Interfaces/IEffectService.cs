using MapleBackEnd.Models.Requests;
using MapleBackEnd.Models.Responses;

namespace MapleBackEnd.Services;

/// <summary>
/// キャラクタ効果の付与・剥奪の業務処理を担当するサービスインターフェース。
/// </summary>
public interface IEffectService
{
    /// <summary>
    /// 効果付与のAPIロジック
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<EffectResponseData> AddEffect(AddEffectRequest request, CancellationToken cancellationToken);

    
    Task<bool> DeleteEffect(int id, DeleteEffectRequest request, CancellationToken cancellationToken);
}
