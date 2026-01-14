using System;
using System.Collections.Generic;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Domain.Entities;

public class Product : AuditableEntity
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public decimal PriceOriginal { get; set; }
    public decimal PriceSell { get; set; }
    public decimal? DiscountPercent { get; set; }
    public ProductAvailabilityStatus AvailabilityStatus { get; set; } = ProductAvailabilityStatus.InStock;
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; } = 5;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public Guid BrandId { get; set; }
    public decimal? ShippingWeight { get; set; }
    public string? SeoMetaTitle { get; set; }
    public string? SeoMetaDescription { get; set; }
    public string? SeoKeywords { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }

    public Category? Category { get; set; }
    public Brand? Brand { get; set; }
    public ICollection<ProductImage> Images { get; set; } = new HashSet<ProductImage>();
    public ICollection<ProductSpecification> Specifications { get; set; } = new HashSet<ProductSpecification>();
    public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
    public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
}

