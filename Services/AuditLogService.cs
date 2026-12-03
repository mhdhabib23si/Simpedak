using System.Security.Claims;
using SIMPEDAK.Data;
using SIMPEDAK.Models;

namespace SIMPEDAK.Services
{
    public sealed class AuditLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditLogService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public void Record(string action, string? targetType = null, Guid? targetId = null, string? details = null, Guid? actorUserId = null)
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var claimUserId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);

            _context.AuditLogs.Add(new AuditLog
            {
                ActorUserId = actorUserId ?? (Guid.TryParse(claimUserId, out var parsedUserId) ? parsedUserId : null),
                Action = action,
                TargetType = targetType,
                TargetId = targetId,
                Details = details,
                OccurredUtc = DateTime.UtcNow
            });
        }
    }
}
