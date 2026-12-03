using System.ComponentModel.DataAnnotations;

namespace SIMPEDAK.Models
{
    public class AuditLog
    {
        [Key]
        public long Id { get; set; }

        public Guid? ActorUserId { get; set; }

        [Required, StringLength(64)]
        public string Action { get; set; } = string.Empty;

        [StringLength(100)]
        public string? TargetType { get; set; }

        public Guid? TargetId { get; set; }

        [StringLength(500)]
        public string? Details { get; set; }

        public DateTime OccurredUtc { get; set; }
    }
}
