using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Products;

public class ProductDetailViewModel
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string BrandSlug { get; set; } = string.Empty;
    public decimal PriceSell { get; set; }
    public decimal PriceOriginal { get; set; }
    public decimal? DiscountPercent { get; set; }
    public int StockQty { get; set; }
    public ProductAvailabilityStatus AvailabilityStatus { get; set; }
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public IReadOnlyList<string> Highlights { get; set; } = Array.Empty<string>();
    public IReadOnlyList<ProductImageViewModel> Images { get; set; } = Array.Empty<ProductImageViewModel>();
    public IReadOnlyList<ProductSpecificationViewModel> Specifications { get; set; } = Array.Empty<ProductSpecificationViewModel>();
    public IReadOnlyList<ProductCardViewModel> RelatedProducts { get; set; } = Array.Empty<ProductCardViewModel>();
    public IReadOnlyList<ProductReviewViewModel> Reviews { get; set; } = Array.Empty<ProductReviewViewModel>();
    public ProductReviewViewModel? CurrentUserReview { get; set; }
    public bool CanSubmitReview { get; set; }

    public record ProductImageViewModel(Guid Id, string Url, bool IsPrimary);
    public record ProductSpecificationViewModel(string Label, string Value);
    public record ProductReviewViewModel(
        Guid ReviewId,
        string DisplayName,
        string? AvatarUrl,
        decimal Rating,
        string Content,
        DateTimeOffset CreatedAt,
        bool IsVerifiedPurchase);
}

