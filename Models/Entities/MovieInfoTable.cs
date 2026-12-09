using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MapleBackEnd.Models.Entities
{
    public record MovieInfoTable
    {
        [Key]
        public Guid Id {get; set;}

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "NVARCHAR(100)")]
        public string Name {get; set;} = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "NVARCHAR(100)")]
        public string Author {get; set;} = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column(TypeName = "NVARCHAR(200)")]
        public string Path {get; set;} = string.Empty;
    }
}