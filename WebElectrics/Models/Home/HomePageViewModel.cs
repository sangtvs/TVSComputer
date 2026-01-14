using System.Collections.Generic;
using WebElectrics.Models.Products;

namespace WebElectrics.Models.Home;

public class HomePageViewModel
{
    public IReadOnlyList<HomeCategoryCard> Categories { get; init; } = new List<HomeCategoryCard>();
    public IReadOnlyList<ProductCardViewModel> FeaturedProducts { get; init; } = new List<ProductCardViewModel>();
    public IReadOnlyList<ProductCardViewModel> NewArrivals { get; init; } = new List<ProductCardViewModel>();
    public IReadOnlyList<ProductCardViewModel> GamingHighlights { get; init; } = new List<ProductCardViewModel>();
    public IReadOnlyList<ProductCardViewModel> WorkstationHighlights { get; init; } = new List<ProductCardViewModel>();
    public int TotalProductCount { get; init; }
}

public record HomeCategoryCard(string Name, string Slug, string ImageUrl, int ProductCount);

