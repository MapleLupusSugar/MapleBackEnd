using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities;

/// <summary>
/// キャラクタグループテーブル
/// </summary>
[Table("CHARACTER_GROUP", Schema = "dbo")]
public class CharacterGroup
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    [Column("ID")]
    public required int Id {get; set;}

    /// <summary>
    /// 戦闘テーブルの対応ID
    /// </summary>
    [Required]
    [Column("BATTLE_ID")]
    public required int BattleId {get; set;}

    /// <summary>
    /// グループ名
    /// </summary>
    [Required]
    [Column("NAME")]
    [MaxLength(32)]
    public required string Name {get; set;}

    /// <summary>
    /// 行動状態
    /// </summary>
    [Required]
    [Column("STATUS")]
    [MaxLength(32)]
    public required CharacterGroupStatus Status {get; set;} = CharacterGroupStatus.STANDBY;
}