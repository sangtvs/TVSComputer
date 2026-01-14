using System;
using System.Collections.Generic;

namespace WebElectrics.Models.Admin.Promotions;

public class PromotionIndexViewModel
{
    public string? Search { get; set; }
    public string? StatusFilter { get; set; }
    public IReadOnlyList<PromotionListItemViewModel> Items { get; set; } = new List<PromotionListItemViewModel>();

    public int ActiveCount { get; set; }
    public int UpcomingCount { get; set; }
    public int ExpiredCount { get; set; }
    public int InactiveCount { get; set; }
    public int TotalUsageCount { get; set; }

    public int TotalItems { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)TotalItems / PageSize));
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}

