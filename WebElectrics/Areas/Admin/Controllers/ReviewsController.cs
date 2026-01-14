using System;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Models.Admin.Common;
using WebElectrics.Models.Admin.Reviews;
using System.Collections.Generic;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReviewsController : Controller
{
    private readonly ShopDbContext _context;
    private readonly IEmailSenderService _emailSender;
    private readonly ILogger<ReviewsController> _logger;
    private const int PageSize = 10;

    public ReviewsController(ShopDbContext context, IEmailSenderService emailSender, ILogger<ReviewsController> logger)
    {
        _context = context;
        _emailSender = emailSender;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, Guid? productId, decimal? rating, string status = AdminReviewStatuses.All, int page = 1)
    {
        ViewData["Title"] = "Đánh giá sản phẩm";
        ViewData["Breadcrumb"] = "Đánh giá";

        page = Math.Max(1, page);
        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? AdminReviewStatuses.All : status.Trim().ToLowerInvariant();

        IQueryable<Review> reviewsQuery = _context.Reviews
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.User)
            .Include(r => r.ReviewImages);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            reviewsQuery = reviewsQuery.Where(r =>
                r.Title.Contains(keyword) ||
                r.Content.Contains(keyword) ||
                (r.Product != null && r.Product.Name.Contains(keyword)) ||
                (r.User != null && ((r.User.FullName != null && r.User.FullName.Contains(keyword)) || (r.User.Email != null && r.User.Email.Contains(keyword)))));
        }

        if (productId.HasValue)
        {
            reviewsQuery = reviewsQuery.Where(r => r.ProductId == productId.Value);
        }

        if (rating.HasValue)
        {
            reviewsQuery = reviewsQuery.Where(r => r.Rating == rating.Value);
        }

        reviewsQuery = normalizedStatus switch
        {
            AdminReviewStatuses.Visible => reviewsQuery.Where(r => r.IsVisible),
            AdminReviewStatuses.Hidden => reviewsQuery.Where(r => !r.IsVisible),
            AdminReviewStatuses.Flagged => reviewsQuery.Where(r => r.IsFlagged),
            AdminReviewStatuses.Verified => reviewsQuery.Where(r => r.IsVerifiedPurchase),
            _ => reviewsQuery
        };

        var totalItems = await reviewsQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var reviews = await reviewsQuery
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var listItems = reviews.Select(r => new AdminReviewListItemViewModel
        {
            ReviewId = r.ReviewId,
            ProductId = r.ProductId,
            ProductName = r.Product?.Name ?? "Không xác định",
            UserId = r.UserId,
            CustomerName = r.User?.FullName ?? "Khách hàng",
            CustomerEmail = r.User?.Email ?? string.Empty,
            Rating = r.Rating,
            Title = r.Title,
            ContentPreview = r.Content.Length > 140 ? r.Content.Substring(0, 140) + "…" : r.Content,
            IsVisible = r.IsVisible,
            IsFlagged = r.IsFlagged,
            IsVerifiedPurchase = r.IsVerifiedPurchase,
            HelpfulCount = r.HelpfulCount,
            ImageCount = r.ReviewImages.Count(img => !img.IsDeleted),
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        }).ToList();

        var productOptions = await _context.Products
            .AsNoTracking()
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem
            {
                Value = p.ProductId.ToString(),
                Text = p.Name,
                Selected = productId == p.ProductId
            })
            .ToListAsync();

        productOptions.Insert(0, new SelectListItem { Value = string.Empty, Text = "Tất cả sản phẩm", Selected = !productId.HasValue });

        var ratingOptions = new List<SelectListItem>();
        for (decimal value = 5.0m; value >= 1.0m; value -= 0.5m)
        {
            ratingOptions.Add(new SelectListItem
            {
                Value = value.ToString("0.0"),
                Text = value.ToString("0.0"),
                Selected = rating.HasValue && rating.Value == value
            });
        }
        ratingOptions.Insert(0, new SelectListItem { Value = string.Empty, Text = "Tất cả rating", Selected = !rating.HasValue });

        var statusOptions = AdminReviewStatuses.Options
            .Select(option => new SelectListItem
            {
                Value = option.Value,
                Text = option.Label,
                Selected = option.Value == normalizedStatus
            })
            .ToList();

        var viewModel = new AdminReviewIndexViewModel
        {
            Filters = new AdminReviewFilterViewModel
            {
                Search = search,
                ProductId = productId,
                Rating = rating,
                Status = normalizedStatus,
                ProductOptions = productOptions,
                RatingOptions = ratingOptions,
                StatusOptions = statusOptions
            },
            Reviews = listItems,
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
    public async Task<IActionResult> Detail(Guid id)
    {
        ViewData["Title"] = "Chi tiết đánh giá";
        ViewData["Breadcrumb"] = "Đánh giá";

        var review = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.Product)
            .Include(r => r.User)
            .Include(r => r.ReviewImages)
            .FirstOrDefaultAsync(r => r.ReviewId == id);

        if (review == null)
        {
            return NotFound();
        }

        var detail = new AdminReviewDetailViewModel
        {
            ReviewId = review.ReviewId,
            ProductId = review.ProductId,
            ProductName = review.Product?.Name ?? "Không xác định",
            ProductSku = review.Product?.Sku ?? string.Empty,
            UserId = review.UserId,
            CustomerName = review.User?.FullName ?? "Khách hàng",
            CustomerEmail = review.User?.Email ?? string.Empty,
            CustomerPhone = review.User?.PhoneNumber,
            Rating = review.Rating,
            Title = review.Title,
            Content = review.Content,
            IsVisible = review.IsVisible,
            IsFlagged = review.IsFlagged,
            FlagReason = review.FlagReason,
            IsVerifiedPurchase = review.IsVerifiedPurchase,
            HelpfulCount = review.HelpfulCount,
            CreatedAt = review.CreatedAt,
            UpdatedAt = review.UpdatedAt,
            Images = review.ReviewImages.Where(img => !img.IsDeleted).Select(img => img.ImagePath).ToList()
        };

        return View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleVisibility(Guid id, string? returnUrl)
    {
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewId == id);
        if (review == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy đánh giá.";
            return RedirectToAction(nameof(Index));
        }

        review.IsVisible = !review.IsVisible;
        review.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        await RecalculateProductReviewStatsAsync(review.ProductId);

        TempData["SuccessMessage"] = review.IsVisible ? "Đã hiển thị lại đánh giá." : "Đã ẩn đánh giá.";

        return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Index)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Flag(Guid id, AdminReviewFlagInputModel model, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Vui lòng nhập lý do gắn cờ hợp lệ.";
            return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Detail), new { id }));
        }

        var review = await _context.Reviews
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.ReviewId == id);

        if (review == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy đánh giá.";
            return RedirectToAction(nameof(Index));
        }

        if (review.IsFlagged)
        {
            TempData["ErrorMessage"] = "Đánh giá đã được gắn cờ trước đó.";
            return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Detail), new { id }));
        }

        review.IsFlagged = true;
        review.FlagReason = model.FlagReason.Trim();
        review.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(review.User?.Email))
        {
            var subject = "[WebElectrics] Đánh giá của bạn đã bị gắn cờ";
            var encodedReason = WebUtility.HtmlEncode(review.FlagReason ?? string.Empty);
            var encodedName = WebUtility.HtmlEncode(review.User.FullName ?? "Bạn");
            var body = $"<p>Chào {encodedName},</p>" +
                       "<p>Đánh giá của bạn đối với sản phẩm đã bị gắn cờ vì lý do sau:</p>" +
                       $"<p>Lý do: {encodedReason}</p>" +
                       "<p>Vui lòng kiểm tra và xử lý đánh giá này.</p>" +
                       "<p>Trân trọng,</p>" +
                       "<p>WebElectrics</p>";

            try
            {
                await _emailSender.SendEmailAsync(review.User.Email, subject, body);
                _logger.LogInformation("Đã gửi email thông báo gắn cờ đánh giá cho {Email}", review.User.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gửi email thông báo gắn cờ đánh giá cho {Email}", review.User.Email);
            }
        }

        TempData["SuccessMessage"] = "Đã gắn cờ đánh giá.";
        return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Index)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unflag(Guid id, string? returnUrl)
    {
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewId == id);
        if (review == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy đánh giá.";
            return RedirectToAction(nameof(Index));
        }

        if (!review.IsFlagged)
        {
            TempData["ErrorMessage"] = "Đánh giá không được gắn cờ.";
            return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Detail), new { id }));
        }

        review.IsFlagged = false;
        review.FlagReason = null;
        review.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã bỏ gắn cờ đánh giá.";
        return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Index)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, string? returnUrl)
    {
        var review = await _context.Reviews.FirstOrDefaultAsync(r => r.ReviewId == id);
        if (review == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy đánh giá.";
            return RedirectToAction(nameof(Index));
        }

        review.IsDeleted = true;
        review.DeletedAt = DateTimeOffset.UtcNow;
        review.IsVisible = false;
        review.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        await RecalculateProductReviewStatsAsync(review.ProductId);

        TempData["SuccessMessage"] = "Đã xóa đánh giá.";
        return RedirectToLocalOr(returnUrl, RedirectToAction(nameof(Index)));
    }

    private async Task RecalculateProductReviewStatsAsync(Guid productId)
    {
        var stats = await _context.Reviews
            .AsNoTracking()
            .Where(r => r.ProductId == productId && !r.IsDeleted && r.IsVisible)
            .GroupBy(r => r.ProductId)
            .Select(g => new
            {
                Count = g.Count(),
                Average = g.Average(r => (double)r.Rating)
            })
            .FirstOrDefaultAsync();

        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product == null)
        {
            _logger.LogWarning("Không tìm thấy sản phẩm với ID: {ProductId}", productId);
            return;
        }

        var average = stats?.Average ?? 0;
        product.TotalReviews = stats?.Count ?? 0;
        product.AverageRating = Math.Round(average, 2);
        product.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Đã cập nhật thống kê đánh giá cho sản phẩm ID: {ProductId}", productId);
    }

    private IActionResult RedirectToLocalOr(string? returnUrl, IActionResult fallback)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return fallback;
    }
}

