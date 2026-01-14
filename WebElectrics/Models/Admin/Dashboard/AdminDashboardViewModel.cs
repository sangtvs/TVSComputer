using System;
using System.Collections.Generic;

namespace WebElectrics.Models.Admin.Dashboard;

public class AdminDashboardViewModel
{
    public decimal RevenueLast24Hours { get; set; }
    public decimal RevenuePrevious24Hours { get; set; }
    public decimal RevenueChangePercentage { get; set; }
    public int ProcessingOrders { get; set; }
    public int FailedVnPayPayments { get; set; }
    public int NewCustomersThisWeek { get; set; }
    public IReadOnlyList<DailyRevenuePoint> DailyRevenue { get; set; } = Array.Empty<DailyRevenuePoint>();
    public IReadOnlyList<OrderStatusDistributionItem> OrderStatusDistribution { get; set; } = Array.Empty<OrderStatusDistributionItem>();
    public IReadOnlyList<RecentOrderItem> RecentOrders { get; set; } = Array.Empty<RecentOrderItem>();
    public IReadOnlyList<RecentReviewItem> RecentReviews { get; set; } = Array.Empty<RecentReviewItem>();
    public IReadOnlyList<OpenTicketItem> OpenTickets { get; set; } = Array.Empty<OpenTicketItem>();
}

public record DailyRevenuePoint(DateTime Date, decimal Amount);

public class OrderStatusDistributionItem
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public string BadgeClass { get; set; } = string.Empty;
}

public class RecentOrderItem
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public string PaymentStatusLabel { get; set; } = string.Empty;
    public string PaymentStatusBadgeClass { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public IReadOnlyList<string> ProductSummaries { get; set; } = Array.Empty<string>();
}

public class RecentReviewItem
{
    public Guid ReviewId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

public class OpenTicketItem
{
    public Guid TicketId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
