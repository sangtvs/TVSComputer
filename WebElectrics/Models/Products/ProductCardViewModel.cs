using System.Linq;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Products;

public class ProductCardViewModel
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public decimal PriceSell { get; set; }
    public decimal PriceOriginal { get; set; }
    public decimal? DiscountPercent { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string AvailabilityBadge { get; set; } = string.Empty;
    public string AvailabilityColor { get; set; } = "success";

    public static ProductCardViewModel FromProduct(Product product)
    {
        var (badge, color) = ResolveAvailabilityBadge(product.AvailabilityStatus, product.StockQty);
        var primaryImage = product.Images?
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .FirstOrDefault();

        return new ProductCardViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Slug = product.Slug,
            ThumbnailUrl = primaryImage?.ImagePath ?? "/uploads/products/placeholder.svg",
            PriceSell = product.PriceSell,
            PriceOriginal = product.PriceOriginal,
            DiscountPercent = product.DiscountPercent,
            AverageRating = product.AverageRating,
            TotalReviews = product.TotalReviews,
            CategoryName = product.Category?.Name ?? string.Empty,
            BrandName = product.Brand?.Name ?? string.Empty,
            AvailabilityBadge = badge,
            AvailabilityColor = color
        };
    }

    public static (string Label, string Color) ResolveAvailabilityBadge(ProductAvailabilityStatus status, int stockQty) => status switch
    {
        ProductAvailabilityStatus.InStock when stockQty > 5 => ("Còn hàng", "success"),
        ProductAvailabilityStatus.InStock when stockQty > 0 => ("Sắp hết", "warning"),
        ProductAvailabilityStatus.OutOfStock => ("Hết hàng", "danger"),
        ProductAvailabilityStatus.ComingSoon => ("Sắp về", "info"),
        ProductAvailabilityStatus.Discontinued => ("Ngừng kinh doanh", "neutral"),
        _ => ("Đang cập nhật", "neutral")
    };
}

