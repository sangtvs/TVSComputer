using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Models.Admin.Reviews;

public static class AdminReviewStatuses
{
    public const string All = "all";
    public const string Visible = "visible";
    public const string Hidden = "hidden";
    public const string Flagged = "flagged";
    public const string Verified = "verified";

    public static readonly IReadOnlyList<(string Value, string Label)> Options = new List<(string, string)>
    {
        (All, "Tất cả"),
        (Visible, "Đang hiển thị"),
        (Hidden, "Đang ẩn"),
        (Flagged, "Đã gắn cờ"),
        (Verified, "Đã xác minh mua hàng")
    };
}

public class AdminReviewIndexViewModel
{
    public AdminReviewFilterViewModel Filters { get; set; } = new();
    public IReadOnlyList<AdminReviewListItemViewModel> Reviews { get; set; } = Array.Empty<AdminReviewListItemViewModel>();
    public AdminPaginationViewModel Pagination { get; set; } = new();
}

public class AdminReviewFilterViewModel
{
    public string? Search { get; set; }
    public Guid? ProductId { get; set; }
    public decimal? Rating { get; set; }
    public string Status { get; set; } = AdminReviewStatuses.All;
    public IReadOnlyList<SelectListItem> ProductOptions { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> RatingOptions { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> StatusOptions { get; set; } = Array.Empty<SelectListItem>();
}

public class AdminReviewListItemViewModel
{
    public Guid ReviewId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ContentPreview { get; set; } = string.Empty;
    public bool IsVisible { get; set; }
    public bool IsFlagged { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public int HelpfulCount { get; set; }
    public int ImageCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminReviewDetailViewModel
{
    public Guid ReviewId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSku { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }
    public decimal Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsVisible { get; set; }
    public bool IsFlagged { get; set; }
    public string? FlagReason { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public int HelpfulCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public IReadOnlyList<string> Images { get; set; } = Array.Empty<string>();
}

public class AdminReviewFlagInputModel
{
    [Required]
    [StringLength(500)]
    public string FlagReason { get; set; } = string.Empty;
}
