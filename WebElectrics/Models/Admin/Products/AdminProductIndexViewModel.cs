using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Products;

public class AdminProductIndexViewModel
{
    public AdminProductFilterViewModel Filters { get; set; } = new();
    public IReadOnlyList<AdminProductListItemViewModel> Products { get; set; } = Array.Empty<AdminProductListItemViewModel>();
    public IReadOnlyList<AdminFilterOption<Guid?>> CategoryOptions { get; set; } = Array.Empty<AdminFilterOption<Guid?>>();
    public IReadOnlyList<AdminFilterOption<Guid?>> BrandOptions { get; set; } = Array.Empty<AdminFilterOption<Guid?>>();
    public IReadOnlyList<AdminFilterOption<ProductAvailabilityStatus?>> AvailabilityOptions { get; set; } = Array.Empty<AdminFilterOption<ProductAvailabilityStatus?>>();
    public AdminProductSummaryViewModel Summary { get; set; } = new();
    public AdminPaginationViewModel Pagination { get; set; } = new();
}

public class AdminProductFilterViewModel
{
    public string? Search { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public ProductAvailabilityStatus? Availability { get; set; }
}

public class AdminProductListItemViewModel
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public decimal PriceOriginal { get; set; }
    public decimal PriceSell { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public ProductAvailabilityStatus AvailabilityStatus { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public int TotalSold { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public class AdminProductSummaryViewModel
{
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public decimal InventoryValue { get; set; }
}

public class AdminFilterOption<T>
{
    public T? Value { get; set; }
    public string Label { get; set; } = string.Empty;
    public int? Count { get; set; }
}

public class AdminPaginationViewModel
{
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }
    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling((double)TotalItems / PageSize));
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}

public class AdminProductDetailViewModel
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public ProductAvailabilityStatus AvailabilityStatus { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public decimal PriceOriginal { get; set; }
    public decimal PriceSell { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public int TotalSold { get; set; }
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public string? SeoMetaTitle { get; set; }
    public string? SeoMetaDescription { get; set; }
    public string? SeoKeywords { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public IReadOnlyList<AdminProductDetailImage> Images { get; set; } = Array.Empty<AdminProductDetailImage>();
    public IReadOnlyList<AdminProductDetailSpecification> Specifications { get; set; } = Array.Empty<AdminProductDetailSpecification>();
}

public record AdminProductDetailImage(string Url, bool IsPrimary, int DisplayOrder);

public record AdminProductDetailSpecification(string Label, string Value, int DisplayOrder);

public class AdminProductEditViewModel
{
    public Guid ProductId { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Sku { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Barcode { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PriceOriginal { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PriceSell { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQty { get; set; }

    [Range(0, int.MaxValue)]
    public int LowStockThreshold { get; set; } = 5;

    [Required]
    public Guid CategoryId { get; set; }

    [Required]
    public Guid BrandId { get; set; }

    [Required]
    public ProductAvailabilityStatus AvailabilityStatus { get; set; } = ProductAvailabilityStatus.InStock;

    [StringLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    [StringLength(160)]
    public string? SeoMetaTitle { get; set; }

    [StringLength(255)]
    public string? SeoMetaDescription { get; set; }

    [StringLength(255)]
    public string? SeoKeywords { get; set; }

    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> BrandOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> AvailabilityOptions { get; set; } = Array.Empty<SelectListItem>();
}
