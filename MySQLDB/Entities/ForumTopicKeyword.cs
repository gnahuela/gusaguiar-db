using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("ForumTopicKeyword")]
    public class ForumTopicKeyword : BaseEntity
    {
        [Required]
        public int ForumTopicId { get; set; }

        [ForeignKey(nameof(ForumTopicId))]
        public virtual ForumTopic ForumTopic { get; set; }

        [Required]
        [MaxLength(60)]
        public string Keyword { get; set; }
    }
}