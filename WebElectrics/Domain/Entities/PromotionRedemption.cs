using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class PromotionRedemption : AuditableEntity
{
    public Guid PromotionRedemptionId { get; set; }
    public Guid PromotionId { get; set; }
    public Guid UserId { get; set; }
    public int UsageCount { get; set; }

    public Promotion Promotion { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}

