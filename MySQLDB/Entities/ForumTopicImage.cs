using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("ForumTopicImage")]
    public class ForumTopicImage : CrudEntity
    {
        [Required]
        public int ForumTopicId { get; set; }

        [ForeignKey(nameof(ForumTopicId))]
        public virtual ForumTopic ForumTopic { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; }

        [Required]
        [Column(TypeName = "TINYINT")]
        public byte SortOrder { get; set; } = 0;
    }
}