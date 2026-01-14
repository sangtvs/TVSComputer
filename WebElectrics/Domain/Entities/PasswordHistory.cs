using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class PasswordHistory : AuditableEntity
{
    public Guid PasswordHistoryId { get; set; }
    public Guid UserId { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;

    public ApplicationUser? User { get; set; }
}

