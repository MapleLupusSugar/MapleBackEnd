using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities
{
    /// <summary>
    /// 動画情報テーブルのエンティティクラス
    /// </summary>
    [Table("MOVIE_INFO", Schema = "dbo")]
    public class MovieInfo
    {
        /// <summary>
        /// 動画ID　GUIDv4
        /// </summary>
        [Key]
        [Column("ID")]
        public Guid Id {get; set;}

        /// <summary>
        /// 動画名
        /// </summary>
        [Required]
        [MaxLength(255)]
        [Column("NAME", TypeName = "NVARCHAR(255)")]
        public string Name {get; set;} = string.Empty;

        /// <summary>
        /// 動画投稿者名
        /// </summary>
        [Required]
        [MaxLength(255)]
        [Column("AUTHOR", TypeName = "NVARCHAR(255)")]
        public string Author {get; set;} = string.Empty;

        /// <summary>
        /// ファイルの物理名
        /// </summary>
        [Required]
        [MaxLength(2048)]
        [Column("PATH", TypeName = "NVARCHAR(2048)")]
        public string Path {get; set;} = string.Empty;

        /// <summary>
        /// レコード作成日時
        /// </summary>
        [Required]
        [Column("CREATE_DATETIME")]
        public DateTimeOffset CreateDateTime {get; set;}

        /// <summary>
        /// レコード更新日時
        /// </summary>
        [Required]
        [Column("UPDATE_DATETIME")]
        public DateTimeOffset UpdateDateTime {get; set;}
    }
}