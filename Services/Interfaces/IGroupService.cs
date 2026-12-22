using MapleBackEnd.Models.Requests;

namespace MapleBackEnd.Services;

/// <summary>
/// キャラクタグループの手番操作の業務処理を担当するサービスインターフェース。
/// </summary>
public interface IGroupService
{
    /// <summary>
    /// 行動状態を進める
    /// </summary>
    /// <param name="groupId">キャラクタグループID</param>
    /// <param name="request">リクエストボディ</param>
    /// <param name="cancellationToken">キャンセルトークン</param>
    /// <returns></returns>
    Task<bool> TransitStatus(int groupId, TransitStatusRequest request, CancellationToken cancellationToken);
}
