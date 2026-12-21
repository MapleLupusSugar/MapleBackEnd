namespace MapleBackEnd.Services;

/// <summary>
/// 戦闘状態取得処理の結果種別。
/// </summary>
public enum BattleStateResultKind
{
    /// <summary>
    /// 戦闘状態の取得に成功した。
    /// </summary>
    Success,

    /// <summary>
    /// 指定されたREVISIONと現在のREVISIONが一致した。
    /// </summary>
    Unchanged,

    /// <summary>
    /// 指定された戦闘が存在しない。
    /// </summary>
    NotFound
}
