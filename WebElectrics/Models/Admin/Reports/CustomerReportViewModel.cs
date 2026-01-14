using System;
using System.Collections.Generic;

namespace WebElectrics.Models.Admin.Reports;

public class CustomerReportViewModel
{
    public int TotalCustomers { get; set; }
    public int NewCustomersLast30Days { get; set; }
    public int ActiveCustomersLast30Days { get; set; }
    public int ReturningCustomersCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }

    public IReadOnlyList<CustomerSpendingSummary> TopCustomersBySpending { get; set; } = Array.Empty<CustomerSpendingSummary>();
    public IReadOnlyList<CustomerRecentSummary> NewestCustomers { get; set; } = Array.Empty<CustomerRecentSummary>();
    public IReadOnlyList<CustomerChurnSummary> InactiveCustomers { get; set; } = Array.Empty<CustomerChurnSummary>();
    public IReadOnlyList<ProvinceDistributionItem> ProvinceDistribution { get; set; } = Array.Empty<ProvinceDistributionItem>();
}

public class CustomerSpendingSummary
{
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal TotalSpent { get; set; }
    public int OrdersCount { get; set; }
    public DateTimeOffset LastOrderAt { get; set; }
}

public class CustomerRecentSummary
{
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public bool HasPlacedOrder { get; set; }
}

public class CustomerChurnSummary
{
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTimeOffset? LastOrderAt { get; set; }
    public int CompletedOrders { get; set; }
}

public class ProvinceDistributionItem
{
    public string Province { get; set; } = string.Empty;
    public int OrdersCount { get; set; }
    public decimal TotalRevenue { get; set; }
}

