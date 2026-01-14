using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Products;

public class ProductListPageViewModel
{
    public IReadOnlyCollection<ProductCardViewModel> Products { get; init; } = Array.Empty<ProductCardViewModel>();
    public IReadOnlyCollection<CategoryFilterItem> Categories { get; init; } = Array.Empty<CategoryFilterItem>();
    public IReadOnlyCollection<BrandFilterItem> Brands { get; init; } = Array.Empty<BrandFilterItem>();
    public IReadOnlyCollection<AvailabilityFilterItem> AvailabilityOptions { get; init; } = Array.Empty<AvailabilityFilterItem>();

    public ProductListFilter Filter { get; init; } = new();

    public int TotalItems { get; init; }
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)Filter.PageSize);
    public int StartItem => (Filter.Page - 1) * Filter.PageSize + 1;
    public int EndItem => Math.Min(Filter.Page * Filter.PageSize, TotalItems);

    public string? CurrentCategoryName { get; init; }
    public string? CurrentBrandName { get; init; }
    public IReadOnlyCollection<string> AppliedFilters { get; init; } = Array.Empty<string>();

    public record CategoryFilterItem(string Name, string Slug, int ProductCount, bool IsActive);
    public record BrandFilterItem(string Name, string Slug, int ProductCount, bool IsActive);
    public record AvailabilityFilterItem(string Label, ProductAvailabilityStatus? Status, bool IsActive);
}

