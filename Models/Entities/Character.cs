using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities;

/// <summary>
/// キャラクタテーブル
/// </summary>
[Table("CHARACTER", Schema = "dbo")]
public class Character
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    [Column("ID")]
    public int Id {get; set;}

    /// <summary>
    /// キャラクタ名
    /// </summary>
    [Required]
    [Column("NAME")]
    [MaxLength(32)]
    public required string Name {get; set;} = null!;

    /// <summary>
    /// キャラクタの属するグループID
    /// </summary>
    [Required]
    [Column("GROUP_ID")]
    public required int GroupId {get; set;}
}