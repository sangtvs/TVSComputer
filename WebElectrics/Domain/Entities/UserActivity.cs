using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class UserActivity : AuditableEntity
{
    public Guid UserActivityId { get; set; }
    public Guid UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? MetadataJson { get; set; }

    public ApplicationUser? User { get; set; }
}

