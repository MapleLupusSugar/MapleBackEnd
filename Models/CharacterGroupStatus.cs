namespace MapleBackEnd.Models;

/// <summary>
/// キャラクタグループの行動状態
/// </summary>
public enum CharacterGroupStatus
{
    /// <summary>
    /// 未行動
    /// </summary>
    STANDBY,

    /// <summary>
    /// 手番中
    /// </summary>
    ACTIVE,

    /// <summary>
    /// 行動済
    /// </summary>
    DONE
}