namespace MapleBackEnd.Models;

/// <summary>
/// キャラクタグループの行動状態
/// </summary>
public enum CharacterGroupStatus : byte
{
    /// <summary>
    /// 未行動
    /// </summary>
    STANDBY = 0,

    /// <summary>
    /// 手番中
    /// </summary>
    ACTIVE = 1,

    /// <summary>
    /// 行動済
    /// </summary>
    DONE = 2
}