using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Models.Admin.Users;

public class AdminUserIndexViewModel
{
    public AdminUserFilterViewModel Filters { get; set; } = new();
    public IReadOnlyList<AdminUserListItemViewModel> Users { get; set; } = Array.Empty<AdminUserListItemViewModel>();
    public AdminUserSummaryViewModel Summary { get; set; } = new();
    public AdminPaginationViewModel Pagination { get; set; } = new();
}

public class AdminUserFilterViewModel
{
    public string? Search { get; set; }
    public string Status { get; set; } = AdminUserStatusFilters.All;
    public IReadOnlyList<SelectListItem> StatusOptions { get; set; } = Array.Empty<SelectListItem>();
}

public static class AdminUserStatusFilters
{
    public const string All = "all";
    public const string Active = "active";
    public const string Locked = "locked";

    public static readonly IReadOnlyList<(string Value, string Label)> AllOptions = new List<(string, string)>
    {
        (All, "Tất cả"),
        (Active, "Đang hoạt động"),
        (Locked, "Đang khóa")
    };
}

public class AdminUserSummaryViewModel
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int LockedUsers { get; set; }
    public int NewThisWeek { get; set; }
}

public class AdminUserListItemViewModel
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool IsLocked { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTimeOffset? LastOrderAt { get; set; }
}

public class AdminUserDetailViewModel
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? AvatarUrl { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool IsLocked { get; set; }
    public bool IsActive { get; set; }
    public bool TwoFactorEnabled { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public int FailedLoginCount { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AverageOrderValue { get; set; }
    public DateTimeOffset? LastOrderAt { get; set; }
    public IReadOnlyList<AdminUserOrderSummaryViewModel> RecentOrders { get; set; } = Array.Empty<AdminUserOrderSummaryViewModel>();
    public IReadOnlyList<AdminUserActivitySummaryViewModel> RecentActivities { get; set; } = Array.Empty<AdminUserActivitySummaryViewModel>();
}

public class AdminUserOrderSummaryViewModel
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class AdminUserActivitySummaryViewModel
{
    public string ActivityType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
