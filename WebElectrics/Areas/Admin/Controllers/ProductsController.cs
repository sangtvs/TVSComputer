using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Products;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly ShopDbContext _context;
    private const int PageSize = 10;

    public ProductsController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, Guid? categoryId, Guid? brandId, ProductAvailabilityStatus? availability, int page = 1)
    {
        ViewData["Title"] = "Quản lý sản phẩm";
        ViewData["Breadcrumb"] = "Sản phẩm";

        page = Math.Max(1, page);

        var productsQuery = _context.Products
            .AsNoTracking()
            .Where(p => !p.IsDeleted);

        var totalProducts = await productsQuery.CountAsync();
        var activeProducts = await productsQuery
            .CountAsync(p => p.AvailabilityStatus != ProductAvailabilityStatus.Discontinued);
        var lowStockProducts = await productsQuery
            .CountAsync(p => p.StockQty <= p.LowStockThreshold && p.StockQty > 0);
        var outOfStockProducts = await productsQuery
            .CountAsync(p => p.StockQty <= 0 || p.AvailabilityStatus == ProductAvailabilityStatus.OutOfStock);
        var inventoryValue = await productsQuery
            .SumAsync(p => (decimal?)p.PriceSell * p.StockQty) ?? 0m;

        var categoryCounts = await productsQuery
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count);

        var brandCounts = await productsQuery
            .GroupBy(p => p.BrandId)
            .Select(g => new { BrandId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.BrandId, x => x.Count);

        var availabilityCounts = await productsQuery
            .GroupBy(p => p.AvailabilityStatus)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var filteredQuery = productsQuery;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            filteredQuery = filteredQuery.Where(p =>
                p.Name.Contains(keyword) ||
                p.Sku.Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            filteredQuery = filteredQuery.Where(p => p.CategoryId == categoryId.Value);
        }

        if (brandId.HasValue)
        {
            filteredQuery = filteredQuery.Where(p => p.BrandId == brandId.Value);
        }

        if (availability.HasValue)
        {
            filteredQuery = filteredQuery.Where(p => p.AvailabilityStatus == availability.Value);
        }

        var totalFilteredItems = await filteredQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalFilteredItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var products = await filteredQuery
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var productIds = products.Select(p => p.ProductId).ToList();
        var soldCounts = productIds.Count == 0
            ? new Dictionary<Guid, int>()
            : await _context.OrderItems
                .AsNoTracking()
                .Where(oi => !oi.IsDeleted && productIds.Contains(oi.ProductId))
                .Where(oi => oi.Order != null && !oi.Order.IsDeleted &&
                    (oi.Order.Status == OrderStatus.Delivered || oi.Order.Status == OrderStatus.Completed))
                .GroupBy(oi => oi.ProductId)
                .Select(g => new { g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToDictionaryAsync(x => x.Key, x => x.Quantity);

        var productViewModels = products.Select(p => MapToListItem(p, soldCounts)).ToList();

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        var categoryOptions = categories
            .Select(c => new AdminFilterOption<Guid?>
            {
                Value = c.CategoryId,
                Label = c.Name,
                Count = categoryCounts.TryGetValue(c.CategoryId, out var count) ? count : 0
            })
            .ToList();

        var brands = await _context.Brands
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.DisplayOrder)
            .ThenBy(b => b.Name)
            .ToListAsync();

        var brandOptions = brands
            .Select(b => new AdminFilterOption<Guid?>
            {
                Value = b.BrandId,
                Label = b.Name,
                Count = brandCounts.TryGetValue(b.BrandId, out var count) ? count : 0
            })
            .ToList();

        var availabilityOptions = Enum.GetValues(typeof(ProductAvailabilityStatus))
            .Cast<ProductAvailabilityStatus>()
            .Select(statusValue => new AdminFilterOption<ProductAvailabilityStatus?>
            {
                Value = statusValue,
                Label = GetAvailabilityLabel(statusValue),
                Count = availabilityCounts.TryGetValue(statusValue, out var count) ? count : 0
            })
            .ToList();

        var viewModel = new AdminProductIndexViewModel
        {
            Filters = new AdminProductFilterViewModel
            {
                Search = search,
                CategoryId = categoryId,
                BrandId = brandId,
                Availability = availability
            },
            Products = productViewModels,
            CategoryOptions = categoryOptions,
            BrandOptions = brandOptions,
            AvailabilityOptions = availabilityOptions,
            Summary = new AdminProductSummaryViewModel
            {
                TotalProducts = totalProducts,
                ActiveProducts = activeProducts,
                LowStockProducts = lowStockProducts,
                OutOfStockProducts = outOfStockProducts,
                InventoryValue = inventoryValue
            },
            Pagination = new AdminPaginationViewModel
            {
                CurrentPage = page,
                PageSize = PageSize,
                TotalItems = totalFilteredItems
            }
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new AdminProductEditViewModel
        {
            AvailabilityStatus = ProductAvailabilityStatus.InStock,
            StockQty = 0,
            LowStockThreshold = 5,
            CategoryOptions = await BuildCategorySelectListAsync(null),
            BrandOptions = await BuildBrandSelectListAsync(null),
            AvailabilityOptions = BuildAvailabilitySelectList(ProductAvailabilityStatus.InStock)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminProductEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.CategoryOptions = await BuildCategorySelectListAsync(model.CategoryId);
            model.BrandOptions = await BuildBrandSelectListAsync(model.BrandId);
            model.AvailabilityOptions = BuildAvailabilitySelectList(model.AvailabilityStatus);
            return View(model);
        }

        var normalizedName = model.Name.Trim();
        var normalizedSku = model.Sku.Trim();

        var skuExists = await _context.Products
            .AnyAsync(p => !p.IsDeleted && p.Sku == normalizedSku);

        if (skuExists)
        {
            ModelState.AddModelError(nameof(model.Sku), "SKU đã tồn tại, vui lòng chọn SKU khác.");
        }

        if (!ModelState.IsValid)
        {
            model.CategoryOptions = await BuildCategorySelectListAsync(model.CategoryId);
            model.BrandOptions = await BuildBrandSelectListAsync(model.BrandId);
            model.AvailabilityOptions = BuildAvailabilitySelectList(model.AvailabilityStatus);
            return View(model);
        }

        var slugBase = GenerateSlug(normalizedName);
        if (string.IsNullOrWhiteSpace(slugBase))
        {
            slugBase = $"product-{Guid.NewGuid():N}";
        }
        var uniqueSlug = await EnsureUniqueProductSlugAsync(slugBase);

        var product = new Product
        {
            ProductId = Guid.NewGuid(),
            Name = normalizedName,
            Slug = uniqueSlug,
            Sku = normalizedSku,
            Barcode = string.IsNullOrWhiteSpace(model.Barcode) ? null : model.Barcode.Trim(),
            PriceOriginal = model.PriceOriginal,
            PriceSell = model.PriceSell,
            StockQty = model.StockQty,
            LowStockThreshold = model.LowStockThreshold,
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            AvailabilityStatus = model.AvailabilityStatus,
            ShortDescription = string.IsNullOrWhiteSpace(model.ShortDescription) ? null : model.ShortDescription.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            SeoMetaTitle = string.IsNullOrWhiteSpace(model.SeoMetaTitle) ? null : model.SeoMetaTitle.Trim(),
            SeoMetaDescription = string.IsNullOrWhiteSpace(model.SeoMetaDescription) ? null : model.SeoMetaDescription.Trim(),
            SeoKeywords = string.IsNullOrWhiteSpace(model.SeoKeywords) ? null : model.SeoKeywords.Trim()
        };

        if (product.PriceOriginal > 0)
        {
            var discountPercent = (1 - (product.PriceSell / product.PriceOriginal)) * 100;
            product.DiscountPercent = Math.Round(discountPercent, 2);
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == product.CategoryId && !c.IsDeleted);
        if (category != null)
        {
            category.UpdatedAt = DateTimeOffset.UtcNow;
        }

        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == product.BrandId && !b.IsDeleted);
        if (brand != null)
        {
            brand.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã tạo sản phẩm mới.";
        return RedirectToAction(nameof(Detail), new { id = product.ProductId });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.Specifications)
            .FirstOrDefaultAsync(p => p.ProductId == id && !p.IsDeleted);

        if (product == null)
        {
            return NotFound();
        }

        var soldCount = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => !oi.IsDeleted
                         && oi.ProductId == id
                         && oi.Order != null
                         && !oi.Order.IsDeleted
                         && (oi.Order.Status == OrderStatus.Delivered || oi.Order.Status == OrderStatus.Completed))
            .SumAsync(oi => (int?)oi.Quantity) ?? 0;

        var detailViewModel = new AdminProductDetailViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Sku = product.Sku,
            Barcode = product.Barcode,
            CategoryName = product.Category?.Name ?? "Chưa phân loại",
            BrandName = product.Brand?.Name ?? "Không xác định",
            AvailabilityStatus = product.AvailabilityStatus,
            StockQty = product.StockQty,
            LowStockThreshold = product.LowStockThreshold,
            PriceOriginal = product.PriceOriginal,
            PriceSell = product.PriceSell,
            AverageRating = product.AverageRating,
            TotalReviews = product.TotalReviews,
            TotalSold = soldCount,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            SeoMetaTitle = product.SeoMetaTitle,
            SeoMetaDescription = product.SeoMetaDescription,
            SeoKeywords = product.SeoKeywords,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
            Images = product.Images
                .Where(img => !img.IsDeleted)
                .OrderByDescending(img => img.IsPrimary)
                .ThenBy(img => img.DisplayOrder)
                .Select(img => new AdminProductDetailImage(img.ImagePath, img.IsPrimary, img.DisplayOrder))
                .ToList(),
            Specifications = product.Specifications
                .Where(spec => !spec.IsDeleted)
                .OrderBy(spec => spec.DisplayOrder)
                .Select(spec => new AdminProductDetailSpecification(spec.Label, spec.Value, spec.DisplayOrder))
                .ToList()
        };

        return View(detailViewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id && !p.IsDeleted);

        if (product == null)
        {
            return NotFound();
        }

        var viewModel = new AdminProductEditViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Sku = product.Sku,
            Barcode = product.Barcode,
            PriceOriginal = product.PriceOriginal,
            PriceSell = product.PriceSell,
            StockQty = product.StockQty,
            LowStockThreshold = product.LowStockThreshold,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            AvailabilityStatus = product.AvailabilityStatus,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            SeoMetaTitle = product.SeoMetaTitle,
            SeoMetaDescription = product.SeoMetaDescription,
            SeoKeywords = product.SeoKeywords,
            CategoryOptions = await BuildCategorySelectListAsync(product.CategoryId),
            BrandOptions = await BuildBrandSelectListAsync(product.BrandId),
            AvailabilityOptions = BuildAvailabilitySelectList(product.AvailabilityStatus)
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminProductEditViewModel model)
    {
        if (id != model.ProductId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            model.CategoryOptions = await BuildCategorySelectListAsync(model.CategoryId);
            model.BrandOptions = await BuildBrandSelectListAsync(model.BrandId);
            model.AvailabilityOptions = BuildAvailabilitySelectList(model.AvailabilityStatus);
            return View(model);
        }

        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id && !p.IsDeleted);
        if (product == null)
        {
            return NotFound();
        }

        product.Name = model.Name.Trim();
        product.Sku = model.Sku.Trim();
        product.Barcode = string.IsNullOrWhiteSpace(model.Barcode) ? null : model.Barcode.Trim();
        product.PriceOriginal = model.PriceOriginal;
        product.PriceSell = model.PriceSell;
        product.StockQty = model.StockQty;
        product.LowStockThreshold = model.LowStockThreshold;
        product.CategoryId = model.CategoryId;
        product.BrandId = model.BrandId;
        product.AvailabilityStatus = model.AvailabilityStatus;
        product.ShortDescription = string.IsNullOrWhiteSpace(model.ShortDescription) ? null : model.ShortDescription.Trim();
        product.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        product.SeoMetaTitle = string.IsNullOrWhiteSpace(model.SeoMetaTitle) ? null : model.SeoMetaTitle.Trim();
        product.SeoMetaDescription = string.IsNullOrWhiteSpace(model.SeoMetaDescription) ? null : model.SeoMetaDescription.Trim();
        product.SeoKeywords = string.IsNullOrWhiteSpace(model.SeoKeywords) ? null : model.SeoKeywords.Trim();
        product.UpdatedAt = DateTimeOffset.UtcNow;

        if (product.PriceOriginal > 0)
        {
            var discountPercent = (1 - (product.PriceSell / product.PriceOriginal)) * 100;
            product.DiscountPercent = Math.Round(discountPercent, 2);
        }
        else
        {
            product.DiscountPercent = null;
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == product.CategoryId && !c.IsDeleted);
        if (category != null)
        {
            category.UpdatedAt = DateTimeOffset.UtcNow;
        }

        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == product.BrandId && !b.IsDeleted);
        if (brand != null)
        {
            brand.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Detail), new { id = product.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var product = await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.ProductId == id && !p.IsDeleted);

        if (product == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy sản phẩm hoặc sản phẩm đã bị xóa.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }

        var hasOrderRelations = await _context.OrderItems
            .AsNoTracking()
            .AnyAsync(oi => oi.ProductId == id && !oi.IsDeleted && oi.Order != null && !oi.Order.IsDeleted);

        if (hasOrderRelations)
        {
            TempData["ErrorMessage"] = "Không thể xóa sản phẩm vì đã có đơn hàng liên quan. Hãy tạm dừng kinh doanh hoặc thay đổi trạng thái sản phẩm.";
            return RedirectToAction(nameof(Index), new { area = "Admin" });
        }

        product.IsDeleted = true;
        product.UpdatedAt = DateTimeOffset.UtcNow;
        product.DeletedAt = DateTimeOffset.UtcNow;
        product.AvailabilityStatus = ProductAvailabilityStatus.Discontinued;

        foreach (var image in product.Images)
        {
            image.IsDeleted = true;
            image.UpdatedAt = DateTimeOffset.UtcNow;
            image.DeletedAt = DateTimeOffset.UtcNow;
        }

        var specifications = await _context.ProductSpecifications
            .Where(spec => spec.ProductId == id && !spec.IsDeleted)
            .ToListAsync();

        foreach (var spec in specifications)
        {
            spec.IsDeleted = true;
            spec.UpdatedAt = DateTimeOffset.UtcNow;
            spec.DeletedAt = DateTimeOffset.UtcNow;
        }

        var cartItems = await _context.CartItems
            .Where(ci => ci.ProductId == id && !ci.IsDeleted)
            .ToListAsync();

        foreach (var cartItem in cartItems)
        {
            cartItem.IsDeleted = true;
            cartItem.UpdatedAt = DateTimeOffset.UtcNow;
            cartItem.DeletedAt = DateTimeOffset.UtcNow;
        }

        var reviews = await _context.Reviews
            .Where(r => r.ProductId == id && !r.IsDeleted)
            .ToListAsync();

        foreach (var review in reviews)
        {
            review.IsDeleted = true;
            review.UpdatedAt = DateTimeOffset.UtcNow;
            review.DeletedAt = DateTimeOffset.UtcNow;
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == product.CategoryId && !c.IsDeleted);
        if (category != null)
        {
            category.UpdatedAt = DateTimeOffset.UtcNow;
        }

        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == product.BrandId && !b.IsDeleted);
        if (brand != null)
        {
            brand.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa sản phẩm khỏi hệ thống.";
        return RedirectToAction(nameof(Index), new { area = "Admin" });
    }

    private async Task<List<SelectListItem>> BuildCategorySelectListAsync(Guid? selectedId)
    {
        if (selectedId.HasValue && selectedId.Value == Guid.Empty)
        {
            selectedId = null;
        }

        var options = new List<SelectListItem>
        {
            new()
            {
                Text = "— Chọn danh mục —",
                Value = string.Empty,
                Disabled = true,
                Selected = !selectedId.HasValue
            }
        };

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        options.AddRange(categories.Select(c => new SelectListItem
        {
            Value = c.CategoryId.ToString(),
            Text = c.Name,
            Selected = selectedId.HasValue && c.CategoryId == selectedId.Value
        }));

        return options;
    }

    private async Task<List<SelectListItem>> BuildBrandSelectListAsync(Guid? selectedId)
    {
        if (selectedId.HasValue && selectedId.Value == Guid.Empty)
        {
            selectedId = null;
        }

        var options = new List<SelectListItem>
        {
            new()
            {
                Text = "— Chọn thương hiệu —",
                Value = string.Empty,
                Disabled = true,
                Selected = !selectedId.HasValue
            }
        };

        var brands = await _context.Brands
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .OrderBy(b => b.DisplayOrder)
            .ThenBy(b => b.Name)
            .ToListAsync();

        options.AddRange(brands.Select(b => new SelectListItem
        {
            Value = b.BrandId.ToString(),
            Text = b.Name,
            Selected = selectedId.HasValue && b.BrandId == selectedId.Value
        }));

        return options;
    }

    private static IEnumerable<SelectListItem> BuildAvailabilitySelectList(ProductAvailabilityStatus selected)
    {
        foreach (ProductAvailabilityStatus status in Enum.GetValues(typeof(ProductAvailabilityStatus)))
        {
            yield return new SelectListItem
            {
                Value = status.ToString(),
                Text = GetAvailabilityLabel(status),
                Selected = status == selected
            };
        }
    }

    private static AdminProductListItemViewModel MapToListItem(Product product, IReadOnlyDictionary<Guid, int> soldCounts)
    {
        var primaryImage = product.Images
            .Where(img => !img.IsDeleted)
            .OrderByDescending(img => img.IsPrimary)
            .ThenBy(img => img.DisplayOrder)
            .FirstOrDefault();

        return new AdminProductListItemViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Sku = product.Sku,
            ThumbnailUrl = primaryImage?.ImagePath,
            CategoryName = product.Category?.Name ?? "Chưa phân loại",
            BrandName = product.Brand?.Name ?? "Không xác định",
            PriceOriginal = product.PriceOriginal,
            PriceSell = product.PriceSell,
            StockQty = product.StockQty,
            LowStockThreshold = product.LowStockThreshold,
            AvailabilityStatus = product.AvailabilityStatus,
            AverageRating = product.AverageRating,
            TotalReviews = product.TotalReviews,
            TotalSold = soldCounts.TryGetValue(product.ProductId, out var sold) ? sold : 0,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    private static string GetAvailabilityLabel(ProductAvailabilityStatus status) => status switch
    {
        ProductAvailabilityStatus.InStock => "Còn hàng",
        ProductAvailabilityStatus.OutOfStock => "Hết hàng",
        ProductAvailabilityStatus.ComingSoon => "Sắp ra mắt",
        ProductAvailabilityStatus.Discontinued => "Ngừng kinh doanh",
        _ => "Không xác định"
    };

    private static string GenerateSlug(string value)
    {
        var slug = RemoveDiacritics(value).Trim().ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", string.Empty);
        slug = Regex.Replace(slug, @"\s+", " ").Trim();
        slug = Regex.Replace(slug, @"\s", "-");
        while (slug.Contains("--", StringComparison.Ordinal))
        {
            slug = slug.Replace("--", "-", StringComparison.Ordinal);
        }
        return slug;
    }

    private static string RemoveDiacritics(string value)
    {
        var normalized = value.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalized)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }

    private async Task<string> EnsureUniqueProductSlugAsync(string baseSlug)
    {
        var slug = baseSlug;
        var suffix = 1;

        while (await _context.Products.AnyAsync(p => !p.IsDeleted && p.Slug == slug))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        return slug;
    }
}

