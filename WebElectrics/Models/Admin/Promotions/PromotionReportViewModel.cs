using System;
using System.Collections.Generic;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Promotions;

public class PromotionReportViewModel
{
    public Guid PromotionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Conditions { get; set; }
    public PromotionDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public int? MaxUsage { get; set; }
    public int UsageCount { get; set; }
    public bool IsActive { get; set; }
    public bool IsForFirstPurchase { get; set; }
    public int? RequiredCompletedOrders { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string DiscountDescription { get; set; } = string.Empty;
    public int? RemainingUsage { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;

    public int TotalOrders { get; set; }
    public int PaidOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalDiscountGiven { get; set; }

    public IReadOnlyList<PromotionReportDailyUsageItem> DailyUsage { get; set; } = Array.Empty<PromotionReportDailyUsageItem>();
    public IReadOnlyList<PromotionReportCustomerItem> TopCustomers { get; set; } = Array.Empty<PromotionReportCustomerItem>();
    public IReadOnlyList<PromotionReportOrderItem> RecentOrders { get; set; } = Array.Empty<PromotionReportOrderItem>();
}

public class PromotionReportDailyUsageItem
{
    public DateOnly Date { get; set; }
    public int OrdersCount { get; set; }
    public decimal Revenue { get; set; }
}

public class PromotionReportCustomerItem
{
    public Guid? UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalDiscount { get; set; }
}

public class PromotionReportOrderItem
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

