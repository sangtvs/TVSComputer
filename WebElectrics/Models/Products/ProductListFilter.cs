using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Products;

public class ProductListFilter
{
    public string? Search { get; set; }
    public string? CategorySlug { get; set; }
    public string? BrandSlug { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public ProductAvailabilityStatus? Availability { get; set; }
    public string? SortOrder { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

