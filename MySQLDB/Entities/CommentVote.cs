using MySQLDB.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("CommentVote")]
    public class CommentVote : CrudEntity
    {
        [Required]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Required]
        public int CommentId { get; set; }
        public virtual Comment Comment { get; set; }

        [Required]
        public VoteType VoteType { get; set; }
    }
}