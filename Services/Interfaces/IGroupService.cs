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
    /// <param name="battleId">戦闘ID</param>
    /// <param name="groupId">キャラクタグループID</param>
    /// <param name="request">リクエストボディ</param>
    /// <param name="cancellationToken">キャンセルトークン</param>
    /// <returns></returns>
    Task<TransitStatusResultKind> TransitStatus(int battleId, int groupId, TransitStatusRequest request, CancellationToken cancellationToken);
}
