using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Models.Admin.Brands;

public class AdminBrandIndexViewModel
{
    public string? Search { get; set; }
    public IReadOnlyList<AdminBrandListItemViewModel> Brands { get; set; } = Array.Empty<AdminBrandListItemViewModel>();
    public AdminBrandSummaryViewModel Summary { get; set; } = new();
    public AdminPaginationViewModel Pagination { get; set; } = new();
}

public class AdminBrandListItemViewModel
{
    public Guid BrandId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsVisible { get; set; }
    public int DisplayOrder { get; set; }
    public string? Website { get; set; }
    public int ProductCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminBrandSummaryViewModel
{
    public int TotalBrands { get; set; }
    public int VisibleBrands { get; set; }
    public int HiddenBrands { get; set; }
}

public class AdminBrandDetailViewModel
{
    public Guid BrandId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoPath { get; set; }
    public string? Website { get; set; }
    public bool IsVisible { get; set; }
    public int DisplayOrder { get; set; }
    public int ProductCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminBrandEditViewModel
{
    public Guid BrandId { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(180)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(300)]
    public string? LogoPath { get; set; }

    [StringLength(255)]
    public string? Website { get; set; }

    public bool IsVisible { get; set; } = true;

    public int DisplayOrder { get; set; }
}
