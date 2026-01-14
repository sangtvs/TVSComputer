using System;
using System.Collections.Generic;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Orders;

public class AdminOrderIndexViewModel
{
    public AdminOrderFilterViewModel Filters { get; set; } = new();
    public IReadOnlyList<AdminOrderStatusCounter> StatusCounters { get; set; } = Array.Empty<AdminOrderStatusCounter>();
    public IReadOnlyList<AdminOrderListItemViewModel> Orders { get; set; } = Array.Empty<AdminOrderListItemViewModel>();
    public AdminOrderPaginationInfo Pagination { get; set; } = new();
}

public class AdminOrderFilterViewModel
{
    public OrderStatus? Status { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string? Search { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class AdminOrderStatusCounter
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public OrderStatus? Status { get; set; }
    public int Count { get; set; }
    public bool IsActive { get; set; }
}

public class AdminOrderPaginationInfo
{
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }
    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)TotalItems / PageSize));
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}
