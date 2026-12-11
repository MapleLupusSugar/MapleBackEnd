using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities
{
    public record MovieInfo
    {
        /// <summary>
        /// 動画ID　GUIDv4
        /// </summary>
        [Key]
        public Guid Id {get; set;}

        /// <summary>
        /// 動画名
        /// </summary>
        [Required]
        [MaxLength(256)]
        [Column(TypeName = "NVARCHAR(256)")]
        public string Name {get; set;} = string.Empty;

        /// <summary>
        /// 動画投稿者名
        /// </summary>
        [Required]
        [MaxLength(256)]
        [Column(TypeName = "NVARCHAR(256)")]
        public string Author {get; set;} = string.Empty;

        /// <summary>
        /// ファイルの物理名
        /// </summary>
        [Required]
        [MaxLength(2048)]
        [Column(TypeName = "NVARCHAR(2048)")]
        public string Path {get; set;} = string.Empty;

        /// <summary>
        /// レコード作成日時
        /// </summary>
        [Required]
        public DateTimeOffset CreateDateTime {get; set;}

        /// <summary>
        /// レコード更新日時
        /// </summary>
        [Required]
        public DateTimeOffset UpdateDateTime {get; set;}
    }
}