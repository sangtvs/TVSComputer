using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebElectrics.Data;
using WebElectrics.Models;
using WebElectrics.Models.Home;
using WebElectrics.Models.Products;

namespace WebElectrics.Controllers;

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
    private readonly ShopDbContext _context;

    public HomeController(ILogger<HomeController> logger, ShopDbContext context)
        {
            _logger = logger;
        _context = context;
        }

    public async Task<IActionResult> Index()
        {
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsVisible)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new HomeCategoryCard(
                c.Name,
                c.Slug,
                string.IsNullOrWhiteSpace(c.ImagePath) ? "/uploads/products/placeholder.svg" : c.ImagePath!,
                c.Products.Count(p => !p.IsDeleted)))
            .Take(8)
            .ToListAsync();

        var featured = await GetProductsAsync(query => query
            .OrderByDescending(p => p.DiscountPercent ?? 0)
            .ThenByDescending(p => p.CreatedAt), 8);

        var newArrivals = await GetProductsAsync(query => query
            .OrderByDescending(p => p.CreatedAt), 8);

        var gamingHighlights = await GetProductsByCategoryAsync("laptop-gaming", 6);
        var workstationHighlights = await GetProductsByCategoryAsync("pc-workstation", 6);
        var totalProducts = await _context.Products.CountAsync(p => !p.IsDeleted);

        var viewModel = new HomePageViewModel
        {
            Categories = categories,
            FeaturedProducts = featured,
            NewArrivals = newArrivals,
            GamingHighlights = gamingHighlights,
            WorkstationHighlights = workstationHighlights,
            TotalProductCount = totalProducts
        };

        return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    private async Task<IReadOnlyList<ProductCardViewModel>> GetProductsAsync(
        Func<IQueryable<Domain.Entities.Product>, IOrderedQueryable<Domain.Entities.Product>> orderBy,
        int take)
    {
        var baseQuery = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => !p.IsDeleted);

        var ordered = orderBy(baseQuery);

        var products = await ordered
            .Take(take)
            .ToListAsync();

        return products.Select(ProductCardViewModel.FromProduct).ToList();
    }

    private async Task<IReadOnlyList<ProductCardViewModel>> GetProductsByCategoryAsync(string categorySlug, int take)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Where(p => !p.IsDeleted && p.Category != null && p.Category.Slug == categorySlug)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .ToListAsync();

        return products.Select(ProductCardViewModel.FromProduct).ToList();
    }
}
