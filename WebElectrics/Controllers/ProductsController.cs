using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Extensions;
using WebElectrics.Models.Products;

namespace WebElectrics.Controllers;

public class ProductsController : Controller
{
    private readonly ShopDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    private static readonly IReadOnlyDictionary<string, string> SortOptions = new Dictionary<string, string>
    {
        ["newest"] = "Sản phẩm mới nhất",
        ["price-asc"] = "Giá: Thấp → Cao",
        ["price-desc"] = "Giá: Cao → Thấp",
        ["rating"] = "Đánh giá cao nhất"
    };

    public ProductsController(ShopDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Route("products")]
    public async Task<IActionResult> Index([FromQuery] ProductListFilter filter)
    {
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 12, 48);

        var productsQuery = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => !p.IsDeleted);

        var appliedFilters = new List<string>();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var keyword = filter.Search.Trim();
            productsQuery = productsQuery.Where(p =>
                p.Name.Contains(keyword) ||
                p.Sku.Contains(keyword) ||
                (p.ShortDescription != null && p.ShortDescription.Contains(keyword)));
            appliedFilters.Add($"Từ khóa: \"{keyword}\"");
        }

        string? currentCategoryName = null;
        if (!string.IsNullOrWhiteSpace(filter.CategorySlug))
        {
            var slug = filter.CategorySlug.Trim().ToLowerInvariant();
            productsQuery = productsQuery.Where(p => p.Category != null && p.Category.Slug == slug);
            var category = await _context.Categories.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Slug == slug);
            if (category != null)
            {
                currentCategoryName = category.Name;
                appliedFilters.Add($"Danh mục: {category.Name}");
            }
        }

        string? currentBrandName = null;
        if (!string.IsNullOrWhiteSpace(filter.BrandSlug))
        {
            var slug = filter.BrandSlug.Trim().ToLowerInvariant();
            productsQuery = productsQuery.Where(p => p.Brand != null && p.Brand.Slug == slug);
            var brand = await _context.Brands.AsNoTracking()
                .FirstOrDefaultAsync(b => b.Slug == slug);
            if (brand != null)
            {
                currentBrandName = brand.Name;
                appliedFilters.Add($"Thương hiệu: {brand.Name}");
            }
        }

        if (filter.MinPrice.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.PriceSell >= filter.MinPrice.Value);
            appliedFilters.Add($"Giá từ {filter.MinPrice.Value:N0}₫");
        }

        if (filter.MaxPrice.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.PriceSell <= filter.MaxPrice.Value);
            appliedFilters.Add($"Giá đến {filter.MaxPrice.Value:N0}₫");
        }

        if (filter.Availability.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.AvailabilityStatus == filter.Availability.Value);
            appliedFilters.Add($"Tình trạng: {GetAvailabilityLabel(filter.Availability.Value)}");
        }

        productsQuery = filter.SortOrder switch
        {
            "price-asc" => productsQuery.OrderBy(p => p.PriceSell),
            "price-desc" => productsQuery.OrderByDescending(p => p.PriceSell),
            "rating" => productsQuery.OrderByDescending(p => p.AverageRating).ThenByDescending(p => p.TotalReviews),
            "newest" => productsQuery.OrderByDescending(p => p.CreatedAt),
            _ => productsQuery.OrderByDescending(p => p.CreatedAt)
        };

        var totalItems = await productsQuery.CountAsync();

        var products = await productsQuery
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var productCards = products.Select(ProductCardViewModel.FromProduct).ToList();

        var categoryFilterItems = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ProductListPageViewModel.CategoryFilterItem(
                c.Name,
                c.Slug,
                c.Products.Count(p => !p.IsDeleted),
                c.Slug == filter.CategorySlug))
            .ToListAsync();

        var brandFilterItems = await _context.Brands
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .Select(b => new ProductListPageViewModel.BrandFilterItem(
                b.Name,
                b.Slug,
                b.Products.Count(p => !p.IsDeleted),
                b.Slug == filter.BrandSlug))
            .ToListAsync();

        var availabilityFilters = Enum.GetValues<ProductAvailabilityStatus>()
            .Select(status => new ProductListPageViewModel.AvailabilityFilterItem(
                GetAvailabilityLabel(status),
                status,
                filter.Availability == status))
            .Prepend(new ProductListPageViewModel.AvailabilityFilterItem("Tất cả", null, filter.Availability == null))
            .ToList();

        var viewModel = new ProductListPageViewModel
        {
            Products = productCards,
            Categories = categoryFilterItems,
            Brands = brandFilterItems,
            AvailabilityOptions = availabilityFilters,
            Filter = filter,
            TotalItems = totalItems,
            CurrentCategoryName = currentCategoryName,
            CurrentBrandName = currentBrandName,
            AppliedFilters = appliedFilters
        };

        ViewBag.SortOptions = SortOptions;

        return View(viewModel);
    }

    [HttpGet("products/{slug}")]
    public async Task<IActionResult> Detail(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return RedirectToAction(nameof(Index));
        }

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.Specifications)
            .FirstOrDefaultAsync(p => p.Slug == slug && !p.IsDeleted);

        if (product == null)
        {
            _logger.LogWarning("Không tìm thấy sản phẩm với slug {Slug}", slug);
            return View("NotFoundProduct", slug);
        }

        var reviews = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Where(r => r.ProductId == product.ProductId && !r.IsDeleted && r.IsVisible)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var totalReviews = reviews.Count;
        var averageRating = totalReviews > 0
            ? Math.Round(Convert.ToDouble(reviews.Average(r => r.Rating)), 1, MidpointRounding.AwayFromZero)
            : 0d;

        var currentUserId = User.GetUserId();
        var currentUserReviewEntity = currentUserId.HasValue
            ? reviews.FirstOrDefault(r => r.UserId == currentUserId.Value)
            : null;

        var canSubmitReview = false;
        if (currentUserId.HasValue && currentUserReviewEntity == null)
        {
            canSubmitReview = await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == currentUserId.Value &&
                            (o.Status == OrderStatus.Delivered || o.Status == OrderStatus.Completed))
                .AnyAsync(o => o.Items.Any(i => i.ProductId == product.ProductId));
        }

        var relatedProducts = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => p.CategoryId == product.CategoryId && p.ProductId != product.ProductId && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .Take(6)
            .ToListAsync();

        var highlightList = Array.Empty<string>();
        if (!string.IsNullOrWhiteSpace(product.ShortDescription))
        {
            highlightList = product.ShortDescription
                .Split(new[] { '.', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => x.Length > 3)
                .Take(5)
                .ToArray();
        }

        var viewModel = new ProductDetailViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Slug = product.Slug,
            Sku = product.Sku,
            CategoryName = product.Category?.Name ?? string.Empty,
            CategorySlug = product.Category?.Slug ?? string.Empty,
            BrandName = product.Brand?.Name ?? string.Empty,
            BrandSlug = product.Brand?.Slug ?? string.Empty,
            PriceSell = product.PriceSell,
            PriceOriginal = product.PriceOriginal,
            DiscountPercent = product.DiscountPercent,
            StockQty = product.StockQty,
            AvailabilityStatus = product.AvailabilityStatus,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            AverageRating = averageRating,
            TotalReviews = totalReviews,
            Highlights = highlightList,
            Images = product.Images
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => new ProductDetailViewModel.ProductImageViewModel(
                    i.ProductImageId,
                    i.ImagePath,
                    i.IsPrimary))
                .ToList(),
            Specifications = product.Specifications
                .OrderBy(s => s.DisplayOrder)
                .Select(s => new ProductDetailViewModel.ProductSpecificationViewModel(s.Label, s.Value))
                .ToList(),
            RelatedProducts = relatedProducts.Select(ProductCardViewModel.FromProduct).ToList(),
            Reviews = reviews.Select(r => new ProductDetailViewModel.ProductReviewViewModel(
                    r.ReviewId,
                    string.IsNullOrWhiteSpace(r.User?.FullName) ? (r.User?.Email ?? "Khách hàng") : r.User!.FullName,
                    r.User?.AvatarUrl,
                    r.Rating,
                    r.Content,
                    r.CreatedAt,
                    r.IsVerifiedPurchase))
                .ToList(),
            CurrentUserReview = currentUserReviewEntity == null
                ? null
                : new ProductDetailViewModel.ProductReviewViewModel(
                    currentUserReviewEntity.ReviewId,
                    string.IsNullOrWhiteSpace(currentUserReviewEntity.User?.FullName)
                        ? (currentUserReviewEntity.User?.Email ?? "Khách hàng")
                        : currentUserReviewEntity.User!.FullName,
                    currentUserReviewEntity.User?.AvatarUrl,
                    currentUserReviewEntity.Rating,
                    currentUserReviewEntity.Content,
                    currentUserReviewEntity.CreatedAt,
                    currentUserReviewEntity.IsVerifiedPurchase),
            CanSubmitReview = canSubmitReview
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpPost("products/{slug}/reviews")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitReview(string slug, ProductReviewInputModel model)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return RedirectToAction(nameof(Index));
        }

        var product = await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Slug == slug && !p.IsDeleted);

        if (product == null)
        {
            TempData["ReviewError"] = "Sản phẩm không tồn tại.";
            return RedirectToAction(nameof(Detail), new { slug });
        }

        var userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Challenge();
        }

        if (model.Rating < 0.5m || model.Rating > 5m || decimal.Remainder(model.Rating * 2, 1m) != 0)
        {
            ModelState.AddModelError(nameof(model.Rating), "Vui lòng chọn số sao hợp lệ (bước 0.5).");
        }

        if (!ModelState.IsValid)
        {
            TempData["ReviewError"] = string.Join(" ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Detail), new { slug });
        }

        var existingReview = await _context.Reviews
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ProductId == product.ProductId && r.UserId == userId.Value && !r.IsDeleted);

        if (existingReview != null)
        {
            TempData["ReviewError"] = "Bạn đã gửi đánh giá cho sản phẩm này trước đó.";
            return RedirectToAction(nameof(Detail), new { slug });
        }

        var qualifyingOrderId = await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId.Value &&
                        (o.Status == OrderStatus.Delivered || o.Status == OrderStatus.Completed))
            .Where(o => o.Items.Any(i => i.ProductId == product.ProductId))
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => o.OrderId)
            .FirstOrDefaultAsync();

        if (qualifyingOrderId == Guid.Empty)
        {
            TempData["ReviewError"] = "Bạn chỉ có thể đánh giá khi đã mua và nhận sản phẩm.";
            return RedirectToAction(nameof(Detail), new { slug });
        }

        var review = new Review
        {
            ReviewId = Guid.NewGuid(),
            ProductId = product.ProductId,
            UserId = userId.Value,
            OrderId = qualifyingOrderId,
            Rating = decimal.Round(model.Rating, 1, MidpointRounding.AwayFromZero),
            Title = string.Empty,
            Content = model.Content.Trim(),
            IsVerifiedPurchase = true,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId.Value
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var aggregate = await _context.Reviews
            .AsNoTracking()
            .Where(r => r.ProductId == product.ProductId && !r.IsDeleted)
            .GroupBy(r => r.ProductId)
            .Select(g => new
            {
                Average = g.Average(r => r.Rating),
                Count = g.Count()
            })
            .FirstOrDefaultAsync();

        var productToUpdate = await _context.Products
            .FirstAsync(p => p.ProductId == product.ProductId);

        if (aggregate == null)
        {
            productToUpdate.AverageRating = 0;
            productToUpdate.TotalReviews = 0;
        }
        else
        {
            productToUpdate.AverageRating = Math.Round(Convert.ToDouble(aggregate.Average), 1, MidpointRounding.AwayFromZero);
            productToUpdate.TotalReviews = aggregate.Count;
        }

        productToUpdate.UpdatedAt = DateTimeOffset.UtcNow;
        productToUpdate.UpdatedBy = userId.Value;

        await _context.SaveChangesAsync();

        TempData["ReviewSuccess"] = "Cảm ơn bạn đã chia sẻ trải nghiệm!";
        return RedirectToAction(nameof(Detail), new { slug });
    }

    private static string GetAvailabilityLabel(ProductAvailabilityStatus status) => status switch
    {
        ProductAvailabilityStatus.InStock => "Còn hàng",
        ProductAvailabilityStatus.OutOfStock => "Hết hàng",
        ProductAvailabilityStatus.ComingSoon => "Sắp về",
        ProductAvailabilityStatus.Discontinued => "Ngừng kinh doanh",
        _ => "Khác"
    };
}

