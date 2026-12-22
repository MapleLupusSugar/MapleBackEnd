using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities;

/// <summary>
/// 操作履歴テーブル
/// </summary>
[Table("OPERATION_HISTORY", Schema = "dbo")]
public class OperationHistory
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    /// <summary>
    /// 戦闘テーブルの対応ID
    /// </summary>
    [Required]
    [Column("BATTLE_ID")]
    public required int BattleId { get; set; }

    /// <summary>
    /// 操作概要
    /// </summary>
    [Required]
    [Column("OPERATION_DESCRIPTION")]
    [MaxLength(1000)]
    public required string Description { get; set; }

    /// <summary>
    /// 操作前Json
    /// </summary>
    [Required]
    [Column("BEFORE_SNAPSHOT")]
    public required string BeforeSnapshot { get; set; }

    /// <summary>
    ///　操作後Json
    /// </summary>
    [Required]
    [Column("AFTER_SNAPSHOT")]
    public required string AfterSnapshot { get; set; }


    /// <summary>
    ///　レコード作成日時UTC
    /// </summary>
    [Required]
    [Column("CREATED_AT")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// この操作をUNDOしたかどうか
    /// UNDO時 trueへ
    /// REDO時 falseへ
    /// </summary>
    [Column("IS_UNDONE")]
    public required bool IsUndone { get; set; }
}