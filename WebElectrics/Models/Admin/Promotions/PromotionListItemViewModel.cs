using System;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Promotions;

public class PromotionListItemViewModel
{
    public Guid PromotionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public PromotionDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public int? MaxUsage { get; set; }
    public int UsageCount { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsForFirstPurchase { get; set; }
    public int? RequiredCompletedOrders { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }

    public string DiscountDescription { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public int? RemainingUsage { get; set; }
    public bool IsLiveNow { get; set; }
    public bool IsUpcoming { get; set; }
    public bool IsExpired { get; set; }
}

