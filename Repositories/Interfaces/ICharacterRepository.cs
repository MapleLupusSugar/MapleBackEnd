namespace MapleBackEnd.Repositories;

/// <summary>
/// グループの行動状態の操作を担当するリポジトリインターフェース。
/// </summary>
public interface ICharacterRepository
{
    /// <summary>
    /// 指定したグループの行動状態を1段階遷移させる。
    /// STANDBYからACTIVE、ACTIVEからDONEへ遷移する。
    /// DONEの場合は更新しない。
    /// </summary>
    /// <param name="groupId">キャラクタグループID。</param>
    /// <param name="cancellationToken">キャンセルトークン。</param>
    /// <returns>更新した場合はtrue、対象が存在しないかDONEの場合はfalse。</returns>
    Task<bool> TransitStatus(int groupId, CancellationToken cancellationToken);

    /// <summary>
    /// 指定した戦闘に属する全グループの行動状態をSTANDBYに初期化する。
    /// </summary>
    /// <param name="battleId">戦闘ID。</param>
    /// <param name="cancellationToken">キャンセルトークン。</param>
    /// <returns>初期化処理の完了を表すタスク。</returns>
    Task InitStatus(int battleId, CancellationToken cancellationToken);
}
