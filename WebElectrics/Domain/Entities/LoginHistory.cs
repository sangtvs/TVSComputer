using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class LoginHistory : AuditableEntity
{
    public Guid LoginHistoryId { get; set; }
    public Guid UserId { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public string? DeviceInfo { get; set; }
    public bool IsSuccessful { get; set; }
    public DateTimeOffset LoggedAt { get; set; } = DateTimeOffset.UtcNow;

    public ApplicationUser? User { get; set; }
}

