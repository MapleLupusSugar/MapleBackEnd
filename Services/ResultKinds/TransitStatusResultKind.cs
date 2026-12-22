namespace MapleBackEnd.Services;

/// <summary>
/// グループの手番遷移処理の結果種別。
/// </summary>
public enum TransitStatusResultKind
{
    /// <summary>
    /// 手番の開始または終了に成功した。
    /// </summary>
    Success,

    /// <summary>
    /// 戦闘が存在しない、REVISIONが一致しない、または指定した戦闘に対象グループが存在しない。
    /// </summary>
    StateConflict,

    /// <summary>
    /// 対象グループが行動済み、または他のグループが行動中のため手番を開始できない。
    /// </summary>
    InvalidTransition
}
