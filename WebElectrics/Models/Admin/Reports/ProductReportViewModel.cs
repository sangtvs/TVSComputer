using System;
using System.Collections.Generic;

namespace WebElectrics.Models.Admin.Reports;

public class ProductReportViewModel
{
    public int TotalProducts { get; set; }
    public int ProductsWithLowStock { get; set; }
    public int ProductsOutOfStock { get; set; }
    public decimal TotalInventoryValue { get; set; }

    public IReadOnlyList<ProductSalesSummary> TopSellingProducts { get; set; } = Array.Empty<ProductSalesSummary>();
    public IReadOnlyList<ProductSalesSummary> TopRevenueProducts { get; set; } = Array.Empty<ProductSalesSummary>();
    public IReadOnlyList<ProductRatingSummary> TopRatedProducts { get; set; } = Array.Empty<ProductRatingSummary>();
    public IReadOnlyList<ProductInventorySummary> LowStockProducts { get; set; } = Array.Empty<ProductInventorySummary>();
    public IReadOnlyList<ProductInventorySummary> HighStockProducts { get; set; } = Array.Empty<ProductInventorySummary>();
}

public class ProductSalesSummary
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSku { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string? BrandName { get; set; }
    public int QuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class ProductRatingSummary
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSku { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string? BrandName { get; set; }
    public double AverageRating { get; set; }
    public int TotalReviews { get; set; }
}

public class ProductInventorySummary
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSku { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string? BrandName { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public decimal UnitPrice { get; set; }
}

