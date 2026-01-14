using System;
using System.Collections.Generic;

namespace WebElectrics.Models.Admin.Reports;

public class RevenueReportViewModel
{
    public decimal RevenueLast24Hours { get; set; }
    public decimal RevenueLast7Days { get; set; }
    public decimal RevenueCurrentMonth { get; set; }
    public int ProcessingOrdersCount { get; set; }
    public int FailedVnPayPaymentsCount { get; set; }
    public int NewCustomersLast7Days { get; set; }

    public IReadOnlyList<DailyRevenuePoint> DailyRevenue { get; set; } = Array.Empty<DailyRevenuePoint>();
    public IReadOnlyList<OrderStatusDistributionItem> OrderStatusDistribution { get; set; } = Array.Empty<OrderStatusDistributionItem>();
    public IReadOnlyList<OrderSummaryItem> RecentOrders { get; set; } = Array.Empty<OrderSummaryItem>();
    public IReadOnlyList<ReviewSummaryItem> RecentReviews { get; set; } = Array.Empty<ReviewSummaryItem>();
    public IReadOnlyList<SupportTicketSummaryItem> OpenTickets { get; set; } = Array.Empty<SupportTicketSummaryItem>();
}

public class DailyRevenuePoint
{
    public DateOnly Date { get; set; }
    public decimal Total { get; set; }
}

public class OrderStatusDistributionItem
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class OrderSummaryItem
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

public class ReviewSummaryItem
{
    public Guid ReviewId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public string ContentPreview { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

public class SupportTicketSummaryItem
{
    public Guid TicketId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string TicketType { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}

