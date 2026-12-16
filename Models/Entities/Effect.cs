using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities;

/// <summary>
/// 効果テーブル
/// </summary>
[Table("EFFECT", Schema = "dbo")]
public class Effect
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    [Column("ID")]
    public required int Id {get; set;}

    /// <summary>
    /// 術者キャラクタID
    /// </summary>
    [Required]
    [Column("CASTER_ID")]
    public required int CasterId {get; set;}

    /// <summary>
    /// 対象キャラクタID
    /// </summary>
    [Required]
    [Column("TARGET_ID")]
    public required int TargetId {get; set;}

    /// <summary>
    /// 効果名
    /// </summary>
    [Required]
    [Column("NAME")]
    [MaxLength(100)]
    public required string Name {get; set;}

    /// <summary>
    /// 効果ラウンド数
    /// nullであれば、永続
    /// </summary>
    [Column("REMINING_TURNS")]
    public int? ReminingTurns {get; set;}

    /// <summary>
    /// 説明(なくてもいいよ)
    /// </summary>
    [Column("DESCRIPTION")]
    [MaxLength(100)]
    public string? Description {get; set;}
}