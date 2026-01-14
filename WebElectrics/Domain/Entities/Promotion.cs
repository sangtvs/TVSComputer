using System;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Domain.Entities;

public class Promotion : AuditableEntity
{
    public Guid PromotionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public PromotionDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public int? MaxUsage { get; set; }
    public int UsageCount { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public bool IsActive { get; set; }
    public string? Conditions { get; set; }
    public bool IsForFirstPurchase { get; set; }
    public int? RequiredCompletedOrders { get; set; }
}

