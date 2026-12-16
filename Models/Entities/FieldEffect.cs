using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities;

/// <summary>
/// フィールド効果テーブル
/// </summary>
[Table("FIELD_EFFECT", Schema = "dbo")]
public class FieldEffect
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

    /// <summary>
    /// 中心座標のX座標値
    /// </summary>
    [Required]
    [Column("CENTER_X")]
    public required int CenterX {get; set;}

    /// <summary>
    /// 中心座標のY座標値
    /// </summary>
    [Required]
    [Column("CENTER_Y")]
    public required int CenterY {get; set;}
    
    /// <summary>
    /// 半径m
    /// </summary>
    [Required]
    [Column("RADIUS")]
    public required int Radius {get; set;}
}