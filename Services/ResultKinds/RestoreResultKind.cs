namespace MapleBackEnd.Services;

/// <summary>
/// UNDO/REDO処理の結果種別。
/// </summary>
public enum RestoreResultKind
{
    /// <summary>
    /// 成功
    /// </summary>
    Success,

    /// <summary>
    /// Revision不一致
    /// </summary>
    StateConflict,

    /// <summary>
    /// 復元すべきsnapshotなし(これ以上UNDOREDOできない)
    /// </summary>
    InvalidOperation
}