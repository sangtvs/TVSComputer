using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class PasswordResetToken : AuditableEntity
{
    public Guid PasswordResetTokenId { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public bool IsUsed { get; set; }

    public ApplicationUser? User { get; set; }
}

