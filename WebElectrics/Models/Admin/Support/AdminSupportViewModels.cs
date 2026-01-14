using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Models.Admin.Support;

public static class AdminSupportTicketStatuses
{
    public const string All = "all";
    public const string Open = "Open";
    public const string InProgress = "In Progress";
    public const string Closed = "Closed";

    public static readonly IReadOnlyList<(string Value, string Label)> Options = new List<(string, string)>
    {
        (All, "Tất cả"),
        (Open, "Đang mở"),
        (InProgress, "Đang xử lý"),
        (Closed, "Đã đóng")
    };
}

public class AdminSupportIndexViewModel
{
    public AdminSupportFilterViewModel Filters { get; set; } = new();
    public IReadOnlyList<AdminSupportListItemViewModel> Tickets { get; set; } = Array.Empty<AdminSupportListItemViewModel>();
    public AdminSupportSummaryViewModel Summary { get; set; } = new();
    public AdminPaginationViewModel Pagination { get; set; } = new();
}

public class AdminSupportFilterViewModel
{
    public string? Search { get; set; }
    public string Status { get; set; } = AdminSupportTicketStatuses.All;
    public OrderTicketType? TicketType { get; set; }
    public TicketPriority? Priority { get; set; }
    public DateTimeOffset? CreatedFrom { get; set; }
    public DateTimeOffset? CreatedTo { get; set; }
    public IReadOnlyList<SelectListItem> StatusOptions { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> TypeOptions { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> PriorityOptions { get; set; } = Array.Empty<SelectListItem>();
}

public class AdminSupportSummaryViewModel
{
    public int TotalTickets { get; set; }
    public int OpenTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int ClosedTickets { get; set; }
}

public class AdminSupportListItemViewModel
{
    public Guid TicketId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public OrderTicketType TicketType { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminSupportDetailViewModel
{
    public Guid TicketId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid? OrderId { get; set; }
    public Guid? UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }
    public string Status { get; set; } = string.Empty;
    public OrderTicketType TicketType { get; set; }
    public TicketPriority Priority { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Response { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
}

public class AdminSupportResponseInputModel
{
    [Required]
    [StringLength(4000)]
    public string Response { get; set; } = string.Empty;
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = AdminSupportTicketStatuses.InProgress;
    [Required]
    public TicketPriority Priority { get; set; } = TicketPriority.Normal;
    public bool CloseTicket { get; set; }
}
