namespace MapleBackEnd.Services;

/// <summary>
/// ラウンド進行処理の結果種別。
/// </summary>
public enum IncrementRoundResultKind
{
    /// <summary>
    /// ラウンドの進行に成功した。
    /// </summary>
    Success,

    /// <summary>
    /// 戦闘が存在しない、または指定されたREVISIONが現在のREVISIONと一致しない。
    /// </summary>
    RevisionConflict,

    /// <summary>
    /// 行動済みではないグループが存在するため、ラウンドを進められない。
    /// </summary>
    RoundNotCompleted
}
