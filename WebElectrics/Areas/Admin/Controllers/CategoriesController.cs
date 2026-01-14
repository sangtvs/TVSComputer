using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Models.Admin.Categories;
using WebElectrics.Models.Admin.Common;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ShopDbContext _context;
    private const int PageSize = 10;

    public CategoriesController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, Guid? parentId, int page = 1)
    {
        ViewData["Title"] = "Danh mục sản phẩm";
        ViewData["Breadcrumb"] = "Danh mục";

        page = Math.Max(1, page);

        var categoriesQuery = _context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            categoriesQuery = categoriesQuery.Where(c => c.Name.Contains(keyword) || c.Slug.Contains(keyword));
        }

        if (parentId.HasValue)
        {
            categoriesQuery = categoriesQuery.Where(c => c.ParentId == parentId.Value);
        }

        var totalItems = await categoriesQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var categories = await categoriesQuery
            .Include(c => c.Parent)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var categoryIds = categories.Select(c => c.CategoryId).ToList();
        var productCounts = categoryIds.Count == 0
            ? new Dictionary<Guid, int>()
            : await _context.Products.AsNoTracking()
                .Where(p => !p.IsDeleted && categoryIds.Contains(p.CategoryId))
                .GroupBy(p => p.CategoryId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

        var listItems = categories.Select(c => new AdminCategoryListItemViewModel
        {
            CategoryId = c.CategoryId,
            Name = c.Name,
            Slug = c.Slug,
            ParentName = c.Parent?.Name,
            DisplayOrder = c.DisplayOrder,
            IsVisible = c.IsVisible,
            ProductCount = productCounts.TryGetValue(c.CategoryId, out var count) ? count : 0,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        }).ToList();

        var parentOptions = await _context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.ParentId == null)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.Name,
                Selected = parentId == c.CategoryId
            })
            .ToListAsync();

        var summary = new AdminCategorySummaryViewModel
        {
            TotalCategories = await _context.Categories.CountAsync(c => !c.IsDeleted),
            VisibleCategories = await _context.Categories.CountAsync(c => !c.IsDeleted && c.IsVisible),
            HiddenCategories = await _context.Categories.CountAsync(c => !c.IsDeleted && !c.IsVisible)
        };

        var viewModel = new AdminCategoryIndexViewModel
        {
            Search = search,
            ParentId = parentId,
            Categories = listItems,
            ParentOptions = parentOptions,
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
    public async Task<IActionResult> Create()
    {
        var model = new AdminCategoryEditViewModel
        {
            ParentOptions = await BuildParentOptionsAsync(null)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminCategoryEditViewModel model)
    {
        if (!await ValidateCategoryAsync(model, null))
        {
            model.ParentOptions = await BuildParentOptionsAsync(model.ParentId);
            return View(model);
        }

        var category = new Category
        {
            CategoryId = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Slug = model.Slug.Trim().ToLowerInvariant(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            Icon = string.IsNullOrWhiteSpace(model.Icon) ? null : model.Icon.Trim(),
            ImagePath = string.IsNullOrWhiteSpace(model.ImagePath) ? null : model.ImagePath.Trim(),
            IsVisible = model.IsVisible,
            ParentId = model.ParentId,
            DisplayOrder = model.DisplayOrder,
            MetaTitle = string.IsNullOrWhiteSpace(model.MetaTitle) ? null : model.MetaTitle.Trim(),
            MetaDescription = string.IsNullOrWhiteSpace(model.MetaDescription) ? null : model.MetaDescription.Trim(),
            MetaKeywords = string.IsNullOrWhiteSpace(model.MetaKeywords) ? null : model.MetaKeywords.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã tạo danh mục mới.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && !c.IsDeleted);
        if (category == null)
        {
            return NotFound();
        }

        var model = new AdminCategoryEditViewModel
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            Icon = category.Icon,
            ImagePath = category.ImagePath,
            IsVisible = category.IsVisible,
            ParentId = category.ParentId,
            DisplayOrder = category.DisplayOrder,
            MetaTitle = category.MetaTitle,
            MetaDescription = category.MetaDescription,
            MetaKeywords = category.MetaKeywords,
            ParentOptions = await BuildParentOptionsAsync(category.ParentId, category.CategoryId)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, AdminCategoryEditViewModel model)
    {
        if (id != model.CategoryId)
        {
            return BadRequest();
        }

        if (!await ValidateCategoryAsync(model, id))
        {
            model.ParentOptions = await BuildParentOptionsAsync(model.ParentId, id);
            return View(model);
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && !c.IsDeleted);
        if (category == null)
        {
            return NotFound();
        }

        category.Name = model.Name.Trim();
        category.Slug = model.Slug.Trim().ToLowerInvariant();
        category.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        category.Icon = string.IsNullOrWhiteSpace(model.Icon) ? null : model.Icon.Trim();
        category.ImagePath = string.IsNullOrWhiteSpace(model.ImagePath) ? null : model.ImagePath.Trim();
        category.IsVisible = model.IsVisible;
        category.ParentId = model.ParentId;
        category.DisplayOrder = model.DisplayOrder;
        category.MetaTitle = string.IsNullOrWhiteSpace(model.MetaTitle) ? null : model.MetaTitle.Trim();
        category.MetaDescription = string.IsNullOrWhiteSpace(model.MetaDescription) ? null : model.MetaDescription.Trim();
        category.MetaKeywords = string.IsNullOrWhiteSpace(model.MetaKeywords) ? null : model.MetaKeywords.Trim();
        category.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật danh mục.";
        return RedirectToAction(nameof(Detail), new { id = category.CategoryId });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Include(c => c.Parent)
            .FirstOrDefaultAsync(c => c.CategoryId == id && !c.IsDeleted);

        if (category == null)
        {
            return NotFound();
        }

        var productCount = await _context.Products.CountAsync(p => !p.IsDeleted && p.CategoryId == id);

        var model = new AdminCategoryDetailViewModel
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            Icon = category.Icon,
            ImagePath = category.ImagePath,
            IsVisible = category.IsVisible,
            ParentId = category.ParentId,
            ParentName = category.Parent?.Name,
            DisplayOrder = category.DisplayOrder,
            MetaTitle = category.MetaTitle,
            MetaDescription = category.MetaDescription,
            MetaKeywords = category.MetaKeywords,
            ProductCount = productCount,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && !c.IsDeleted);
        if (category == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy danh mục.";
            return RedirectToAction(nameof(Index));
        }

        var hasChildren = await _context.Categories.AnyAsync(c => c.ParentId == id && !c.IsDeleted);
        if (hasChildren)
        {
            TempData["ErrorMessage"] = "Không thể xóa danh mục vì còn danh mục con.";
            return RedirectToAction(nameof(Index));
        }

        var hasProducts = await _context.Products.AnyAsync(p => !p.IsDeleted && p.CategoryId == id);
        if (hasProducts)
        {
            TempData["ErrorMessage"] = "Không thể xóa danh mục vì đang có sản phẩm liên quan.";
            return RedirectToAction(nameof(Index));
        }

        category.IsDeleted = true;
        category.DeletedAt = DateTimeOffset.UtcNow;
        category.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa danh mục.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> ValidateCategoryAsync(AdminCategoryEditViewModel model, Guid? currentId)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        var normalizedSlug = model.Slug.Trim().ToLowerInvariant();
        var slugExists = await _context.Categories
            .AnyAsync(c => !c.IsDeleted && c.Slug == normalizedSlug && c.CategoryId != currentId);

        if (slugExists)
        {
            ModelState.AddModelError(nameof(model.Slug), "Slug đã tồn tại, vui lòng chọn slug khác.");
        }

        if (model.ParentId.HasValue && currentId.HasValue && model.ParentId.Value == currentId.Value)
        {
            ModelState.AddModelError(nameof(model.ParentId), "Danh mục cha không thể là chính nó.");
        }

        return ModelState.IsValid;
    }

    private async Task<List<SelectListItem>> BuildParentOptionsAsync(Guid? selectedParentId, Guid? excludeId = null, bool includeEmptyOption = true)
    {
        var query = _context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .AsQueryable();

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.CategoryId != excludeId.Value);
        }

        var categories = await query.ToListAsync();
        var options = new List<SelectListItem>();

        if (includeEmptyOption)
        {
            options.Add(new SelectListItem
            {
                Text = "— Không có —",
                Value = string.Empty,
                Selected = !selectedParentId.HasValue
            });
        }

        options.AddRange(categories.Select(c => new SelectListItem
        {
            Value = c.CategoryId.ToString(),
            Text = c.ParentId == null ? c.Name : $"— {c.Name}",
            Selected = selectedParentId.HasValue && selectedParentId.Value == c.CategoryId
        }));

        return options;
    }
}

