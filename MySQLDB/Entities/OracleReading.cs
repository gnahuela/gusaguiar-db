using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Nodes;

namespace MySQLDB.Entities
{
    [Table("OracleReading")]
    public class OracleReading : CrudEntity
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string UserName { get; set; }

        [Required]
        [MaxLength(255)]
        public string Email { get; set; }

        [MaxLength(20)]
        public string? BirthDate { get; set; }

        [Required]
        [MaxLength(150)]
        public string SpreadName { get; set; }

        [MaxLength(150)]
        public string? Folder { get; set; }

        [MaxLength(1000)]
        public string? Topic { get; set; }

        [Required]
        [MaxLength(5)]
        public string Lang { get; set; }

        [MaxLength(255)]
        public string? OptionA { get; set; }

        [MaxLength(255)]
        public string? OptionB { get; set; }

        [Column(TypeName = "json")]
        public string? PathAJson { get; set; }

        [Column(TypeName = "json")]
        public string? PathBJson { get; set; }

        [Column(TypeName = "json")]
        public string? CardsJson { get; set; }

        [Column(TypeName = "json")]
        public string? ExtraJson { get; set; }

        public string? AiReading { get; set; }

        public User User { get; set; }
    }
}