using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities;

/// <summary>
/// 戦闘テーブル
/// </summary>
[Table("BATTLE", Schema = "dbo")]
public class Battle
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    [Column("ID")]
    public required int Id {get; set;}

    /// <summary>
    /// 戦闘の現在ラウンド数
    /// 1以上の整数
    /// </summary>
    [Required]
    [Column("BATTLE_ROUND")]
    [Range(1, int.MaxValue)]
    public required int BattleRound {get; set;} = 1;

    /// <summary>
    /// 戦闘のバージョン
    /// 1操作によって+1される
    /// 0スタート
    /// </summary>
    [Required]
    [Column("REVISION")]
    [Range(0, int.MaxValue)]
    public required int Revision {get; set;} = 0;
}