// Entities/Notification.cs

using MySQLDB.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MySQLDB.Entities
{
    [Table("Notification")]
    public class Notification : CrudEntity
    {
        [Required]
        public NotificationType Type { get; set; }

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [Required]
        public int TriggeredByUserId { get; set; }
        [ForeignKey("TriggeredByUserId")]
        public virtual User TriggeredByUser { get; set; }

        public int? CommentId { get; set; }
        [ForeignKey("CommentId")]
        public virtual Comment Comment { get; set; }

        [Required]
        public bool IsRead { get; set; } = false;
    }
}