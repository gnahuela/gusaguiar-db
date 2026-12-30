using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("ForumTopicVote")]
    public class ForumTopicVote : CrudEntity
    {
        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        [Required]
        public int ForumTopicId { get; set; }

        [ForeignKey(nameof(ForumTopicId))]
        public virtual ForumTopic ForumTopic { get; set; }

        // 1 = up, -1 = down
        [Required]
        public int VoteType { get; set; }
    }
}