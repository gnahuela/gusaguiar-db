using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("EmailStep")]
    public class EmailStep : CrudEntity
    {
        [Required]
        [MaxLength(333)]
        public string Email { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(2)]
        public string Lang { get; set; }

        [MaxLength(250)]
        public string? Folder { get; set; }

        public int? Step { get; set; }

        public bool Active { get; set; }
    }
}