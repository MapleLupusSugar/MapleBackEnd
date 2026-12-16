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
    public required int Id {get; set;}

    /// <summary>
    /// キャラクタ名
    /// </summary>
    [Required]
    [Column("CHARACTER_NAME")]
    public required string CharacterName {get; set;} = null!;

    /// <summary>
    /// キャラクタの属するグループID
    /// </summary>
    [Required]
    [Column("GROUP_ID")]
    [Range(0, int.MaxValue)]
    public required int GroupId {get; set;} = 0;
}