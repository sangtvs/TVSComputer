using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Models.Admin.Categories;

public class AdminCategoryIndexViewModel
{
    public string? Search { get; set; }
    public Guid? ParentId { get; set; }
    public IReadOnlyList<AdminCategoryListItemViewModel> Categories { get; set; } = Array.Empty<AdminCategoryListItemViewModel>();
    public IReadOnlyList<SelectListItem> ParentOptions { get; set; } = Array.Empty<SelectListItem>();
    public AdminCategorySummaryViewModel Summary { get; set; } = new();
    public AdminPaginationViewModel Pagination { get; set; } = new();
}

public class AdminCategoryListItemViewModel
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ParentName { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsVisible { get; set; }
    public int ProductCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminCategorySummaryViewModel
{
    public int TotalCategories { get; set; }
    public int VisibleCategories { get; set; }
    public int HiddenCategories { get; set; }
}

public class AdminCategoryDetailViewModel
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string? ImagePath { get; set; }
    public bool IsVisible { get; set; }
    public Guid? ParentId { get; set; }
    public string? ParentName { get; set; }
    public int DisplayOrder { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
    public int ProductCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminCategoryEditViewModel
{
    public Guid CategoryId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Icon { get; set; }

    [StringLength(300)]
    public string? ImagePath { get; set; }

    public bool IsVisible { get; set; } = true;

    public Guid? ParentId { get; set; }

    public int DisplayOrder { get; set; }

    [StringLength(160)]
    public string? MetaTitle { get; set; }

    [StringLength(255)]
    public string? MetaDescription { get; set; }

    [StringLength(255)]
    public string? MetaKeywords { get; set; }

    public IEnumerable<SelectListItem> ParentOptions { get; set; } = Array.Empty<SelectListItem>();
}
