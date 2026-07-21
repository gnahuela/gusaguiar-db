using MySQLDB.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("Comment")]
    public class Comment : CrudEntity
    {
        [Required]
        [MaxLength(255)]
        public string ThreadId { get; set; }

        [Required]
        public int UserId { get; set; }

        public virtual User Author { get; set; }

        public int? ParentCommentId { get; set; }
        [ForeignKey("ParentCommentId")]
        public virtual Comment ParentComment { get; set; }

        public int? ReplyingToCommentId { get; set; }
        [ForeignKey("ReplyingToCommentId")]
        public virtual Comment ReplyingToComment { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public int Upvotes { get; set; } = 0;

        [Required]
        public int Downvotes { get; set; } = 0;

        [Required]
        public bool IsDeleted { get; set; } = false;
    }
}