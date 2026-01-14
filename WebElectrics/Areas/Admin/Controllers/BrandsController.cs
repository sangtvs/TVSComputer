using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Models.Admin.Brands;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class BrandsController : Controller
{
    private readonly ShopDbContext _context;
    private const int PageSize = 10;

    public BrandsController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        ViewData["Title"] = "Thương hiệu";
        ViewData["Breadcrumb"] = "Thương hiệu";

        page = Math.Max(1, page);

        var brandsQuery = _context.Brands
            .AsNoTracking()
            .Where(b => !b.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            brandsQuery = brandsQuery.Where(b => b.Name.Contains(keyword) || b.Slug.Contains(keyword));
        }

        var totalItems = await brandsQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var brands = await brandsQuery
            .OrderBy(b => b.DisplayOrder)
            .ThenBy(b => b.Name)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var brandIds = brands.Select(b => b.BrandId).ToList();
        var productCounts = brandIds.Count == 0
            ? new Dictionary<Guid, int>()
            : await _context.Products.AsNoTracking()
                .Where(p => !p.IsDeleted && brandIds.Contains(p.BrandId))
                .GroupBy(p => p.BrandId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

        var listItems = brands.Select(b => new AdminBrandListItemViewModel
        {
            BrandId = b.BrandId,
            Name = b.Name,
            Slug = b.Slug,
            IsVisible = b.IsVisible,
            DisplayOrder = b.DisplayOrder,
            Website = b.Website,
            ProductCount = productCounts.TryGetValue(b.BrandId, out var count) ? count : 0,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt
        }).ToList();

        var summary = new AdminBrandSummaryViewModel
        {
            TotalBrands = await _context.Brands.CountAsync(b => !b.IsDeleted),
            VisibleBrands = await _context.Brands.CountAsync(b => !b.IsDeleted && b.IsVisible),
            HiddenBrands = await _context.Brands.CountAsync(b => !b.IsDeleted && !b.IsVisible)
        };

        var viewModel = new AdminBrandIndexViewModel
        {
            Search = search,
            Brands = listItems,
            Summary = summary,
            Pagination = new AdminPaginationViewModel
            {
                CurrentPage = page,
                PageSize = PageSize,
                TotalItems = totalItems
            }
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AdminBrandEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminBrandEditViewModel model)
    {
        if (!await ValidateBrandAsync(model, null))
        {
            return View(model);
        }

        var brand = new Brand
        {
            BrandId = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Slug = model.Slug.Trim().ToLowerInvariant(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            LogoPath = string.IsNullOrWhiteSpace(model.LogoPath) ? null : model.LogoPath.Trim(),
            Website = string.IsNullOrWhiteSpace(model.Website) ? null : model.Website.Trim(),
            IsVisible = model.IsVisible,
            DisplayOrder = model.DisplayOrder,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _context.Brands.AddAsync(brand);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã tạo thương hiệu mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == id && !b.IsDeleted);
        if (brand == null)
        {
            return NotFound();
        }

        var model = new AdminBrandEditViewModel
        {
            BrandId = brand.BrandId,
            Name = brand.Name,
            Slug = brand.Slug,
            Description = brand.Description,
            LogoPath = brand.LogoPath,
            Website = brand.Website,
            IsVisible = brand.IsVisible,
            DisplayOrder = brand.DisplayOrder
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminBrandEditViewModel model)
    {
        if (id != model.BrandId)
        {
            return BadRequest();
        }

        if (!await ValidateBrandAsync(model, id))
        {
            return View(model);
        }

        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == id && !b.IsDeleted);
        if (brand == null)
        {
            return NotFound();
        }

        brand.Name = model.Name.Trim();
        brand.Slug = model.Slug.Trim().ToLowerInvariant();
        brand.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        brand.LogoPath = string.IsNullOrWhiteSpace(model.LogoPath) ? null : model.LogoPath.Trim();
        brand.Website = string.IsNullOrWhiteSpace(model.Website) ? null : model.Website.Trim();
        brand.IsVisible = model.IsVisible;
        brand.DisplayOrder = model.DisplayOrder;
        brand.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật thương hiệu.";
        return RedirectToAction(nameof(Detail), new { id = brand.BrandId });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id)
    {
        var brand = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.BrandId == id && !b.IsDeleted);
        if (brand == null)
        {
            return NotFound();
        }

        var productCount = await _context.Products.CountAsync(p => !p.IsDeleted && p.BrandId == id);

        var model = new AdminBrandDetailViewModel
        {
            BrandId = brand.BrandId,
            Name = brand.Name,
            Slug = brand.Slug,
            Description = brand.Description,
            LogoPath = brand.LogoPath,
            Website = brand.Website,
            IsVisible = brand.IsVisible,
            DisplayOrder = brand.DisplayOrder,
            ProductCount = productCount,
            CreatedAt = brand.CreatedAt,
            UpdatedAt = brand.UpdatedAt
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.BrandId == id && !b.IsDeleted);
        if (brand == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy thương hiệu.";
            return RedirectToAction(nameof(Index));
        }

        var hasProducts = await _context.Products.AnyAsync(p => !p.IsDeleted && p.BrandId == id);
        if (hasProducts)
        {
            TempData["ErrorMessage"] = "Không thể xóa thương hiệu vì đang có sản phẩm liên quan.";
            return RedirectToAction(nameof(Index));
        }

        brand.IsDeleted = true;
        brand.DeletedAt = DateTimeOffset.UtcNow;
        brand.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa thương hiệu.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> ValidateBrandAsync(AdminBrandEditViewModel model, Guid? currentId)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        var normalizedSlug = model.Slug.Trim().ToLowerInvariant();
        var slugExists = await _context.Brands
            .AnyAsync(b => !b.IsDeleted && b.Slug == normalizedSlug && b.BrandId != currentId);

        if (slugExists)
        {
            ModelState.AddModelError(nameof(model.Slug), "Slug đã tồn tại, vui lòng chọn slug khác.");
        }

        return ModelState.IsValid;
    }
}

