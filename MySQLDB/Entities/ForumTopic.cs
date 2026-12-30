using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("ForumTopic")]
    public class ForumTopic : CrudEntity
    {
        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }

        [Required]
        [MaxLength(180)]
        public string Title { get; set; }

        [Required]
        [Column(TypeName = "TEXT")]
        public string Content { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = "General";

        // 'general', 'oracle_card', 'oracle_spread', 'teaching'
        [Required]
        [MaxLength(50)]
        public string ContextType { get; set; } = "general";

        [MaxLength(100)]
        public string? ContextId { get; set; }

        [MaxLength(150)]
        public string? ContextLabel { get; set; }

        [Column(TypeName = "JSON")]
        public string? ContextMeta { get; set; }

        [Required]
        public int Upvotes { get; set; } = 1;

        [Required]
        public int Downvotes { get; set; } = 0;

        [Required]
        public bool IsDeleted { get; set; } = false;

        [Required]
        public bool IsHidden { get; set; } = false;

        public virtual ICollection<ForumTopicImage> Images { get; set; } = new List<ForumTopicImage>();
        public virtual ICollection<ForumTopicKeyword> Keywords { get; set; } = new List<ForumTopicKeyword>();
        public virtual ICollection<ForumTopicVote> Votes { get; set; } = new List<ForumTopicVote>();
    }
}