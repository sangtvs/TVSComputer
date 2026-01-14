using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Promotions;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PromotionsController : Controller
{
    private readonly ShopDbContext _context;
    private const int PageSize = 10;

    public PromotionsController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status, int page = 1)
    {
        ViewData["Title"] = "Khuyến mãi & Coupon";
        ViewData["Breadcrumb"] = "Khuyến mãi";

        page = Math.Max(1, page);

        var now = DateTimeOffset.UtcNow;
        var allPromotions = await _context.Promotions
            .AsNoTracking()
            .OrderByDescending(p => p.StartDate)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync();

        var mappedItems = allPromotions
            .Select(p => MapToListItem(p, now))
            .Where(item => !item.IsDeleted)
            .ToList();

        var filteredItems = mappedItems.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            filteredItems = filteredItems.Where(item =>
                item.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                item.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status)
            ? null
            : status.Trim().ToLowerInvariant();

        filteredItems = normalizedStatus switch
        {
            "active" => filteredItems.Where(item => item.IsLiveNow),
            "upcoming" => filteredItems.Where(item => item.IsUpcoming),
            "expired" => filteredItems.Where(item => item.IsExpired),
            "inactive" => filteredItems.Where(item => !item.IsLiveNow && !item.IsUpcoming && !item.IsExpired),
            _ => filteredItems
        };

        var list = filteredItems.ToList();
        var totalItems = list.Count;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var pagedItems = list
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToList();

        var viewModel = new PromotionIndexViewModel
        {
            Search = search,
            StatusFilter = normalizedStatus,
            Items = pagedItems,
            ActiveCount = mappedItems.Count(item => item.IsLiveNow),
            UpcomingCount = mappedItems.Count(item => item.IsUpcoming),
            ExpiredCount = mappedItems.Count(item => item.IsExpired),
            InactiveCount = mappedItems.Count(item => !item.IsLiveNow && !item.IsUpcoming && !item.IsExpired),
            TotalUsageCount = mappedItems.Sum(item => item.UsageCount),
            TotalItems = totalItems,
            CurrentPage = page,
            PageSize = PageSize
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Thêm khuyến mãi";
        ViewData["Breadcrumb"] = "Tạo khuyến mãi";

        var model = new PromotionUpsertViewModel
        {
            StartDate = DateTimeOffset.UtcNow,
            EndDate = DateTimeOffset.UtcNow.AddMonths(1),
            DiscountTypeOptions = BuildDiscountTypeSelectList(PromotionDiscountType.Percentage)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PromotionUpsertViewModel model)
    {
        if (!await ValidatePromotionAsync(model, null))
        {
            model.DiscountTypeOptions = BuildDiscountTypeSelectList(model.DiscountType);
            return View(model);
        }

        var userId = GetCurrentUserId();
        var promotion = new Promotion
        {
            PromotionId = Guid.NewGuid(),
            Name = model.Name.Trim(),
            Code = model.Code.Trim().ToUpperInvariant(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            Conditions = string.IsNullOrWhiteSpace(model.Conditions) ? null : model.Conditions.Trim(),
            DiscountType = model.DiscountType,
            DiscountValue = SanitizeDecimal(model.DiscountValue),
            MinimumOrderAmount = NormalizeNullableDecimal(model.MinimumOrderAmount),
            MaxUsage = model.MaxUsage,
            UsageCount = 0,
            IsForFirstPurchase = model.IsForFirstPurchase,
            RequiredCompletedOrders = model.RequiredCompletedOrders,
            StartDate = model.StartDate.ToUniversalTime(),
            EndDate = model.EndDate.ToUniversalTime(),
            IsActive = model.IsActive,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId
        };

        await _context.Promotions.AddAsync(promotion);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Tạo khuyến mãi thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null || promotion.IsDeleted)
        {
            return NotFound();
        }

        ViewData["Title"] = "Chỉnh sửa khuyến mãi";
        ViewData["Breadcrumb"] = "Chỉnh sửa khuyến mãi";

        var model = new PromotionUpsertViewModel
        {
            PromotionId = promotion.PromotionId,
            Name = promotion.Name,
            Code = promotion.Code,
            Description = promotion.Description,
            Conditions = promotion.Conditions,
            DiscountType = promotion.DiscountType,
            DiscountValue = promotion.DiscountValue,
            MinimumOrderAmount = promotion.MinimumOrderAmount,
            MaxUsage = promotion.MaxUsage,
            IsForFirstPurchase = promotion.IsForFirstPurchase,
            RequiredCompletedOrders = promotion.RequiredCompletedOrders,
            StartDate = promotion.StartDate,
            EndDate = promotion.EndDate,
            IsActive = promotion.IsActive,
            DiscountTypeOptions = BuildDiscountTypeSelectList(promotion.DiscountType)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, PromotionUpsertViewModel model)
    {
        if (id != model.PromotionId)
        {
            return BadRequest();
        }

        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null || promotion.IsDeleted)
        {
            return NotFound();
        }

        if (!await ValidatePromotionAsync(model, promotion))
        {
            model.DiscountTypeOptions = BuildDiscountTypeSelectList(model.DiscountType);
            return View(model);
        }

        var userId = GetCurrentUserId();
        promotion.Name = model.Name.Trim();
        promotion.Code = model.Code.Trim().ToUpperInvariant();
        promotion.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        promotion.Conditions = string.IsNullOrWhiteSpace(model.Conditions) ? null : model.Conditions.Trim();
        promotion.DiscountType = model.DiscountType;
        promotion.DiscountValue = SanitizeDecimal(model.DiscountValue);
        promotion.MinimumOrderAmount = NormalizeNullableDecimal(model.MinimumOrderAmount);
        promotion.MaxUsage = model.MaxUsage;
        promotion.IsForFirstPurchase = model.IsForFirstPurchase;
        promotion.RequiredCompletedOrders = model.RequiredCompletedOrders;
        promotion.StartDate = model.StartDate.ToUniversalTime();
        promotion.EndDate = model.EndDate.ToUniversalTime();
        promotion.IsActive = model.IsActive;
        promotion.UpdatedAt = DateTimeOffset.UtcNow;
        promotion.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Cập nhật khuyến mãi thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null || promotion.IsDeleted)
        {
            TempData["ErrorMessage"] = "Không tìm thấy khuyến mãi.";
            return RedirectToAction(nameof(Index));
        }

        var userId = GetCurrentUserId();
        promotion.IsDeleted = true;
        promotion.IsActive = false;
        promotion.DeletedAt = DateTimeOffset.UtcNow;
        promotion.DeletedBy = userId;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa khuyến mãi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Report(Guid? id)
    {
        var promotionId = id;
        if (!promotionId.HasValue)
        {
            promotionId = await _context.Promotions
                .AsNoTracking()
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.IsActive)
                .ThenBy(p => p.StartDate)
                .Select(p => (Guid?)p.PromotionId)
                .FirstOrDefaultAsync();
        }

        if (!promotionId.HasValue)
        {
            TempData["ErrorMessage"] = "Chưa có khuyến mãi nào để báo cáo.";
            return RedirectToAction(nameof(Index));
        }

        var promotion = await _context.Promotions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PromotionId == promotionId.Value);

        if (promotion == null || promotion.IsDeleted)
        {
            return NotFound();
        }

        ViewData["Title"] = "Báo cáo khuyến mãi";
        ViewData["Breadcrumb"] = "Báo cáo khuyến mãi";

        var report = await BuildPromotionReportAsync(promotion);
        return View(report);
    }

    private async Task<PromotionReportViewModel> BuildPromotionReportAsync(Promotion promotion)
    {
        var now = DateTimeOffset.UtcNow;
        var ordersQuery = _context.Orders
            .AsNoTracking()
            .Where(o => o.AppliedPromotionId == promotion.PromotionId);

        var paidOrdersQuery = ordersQuery.Where(o => o.PaymentStatus == PaymentStatus.Paid);
        var completedOrdersQuery = ordersQuery.Where(o => o.Status == OrderStatus.Completed);
        var cancelledOrdersQuery = ordersQuery.Where(o => o.Status == OrderStatus.Cancelled);

        var totalOrders = await ordersQuery.CountAsync();
        var paidOrders = await paidOrdersQuery.CountAsync();
        var completedOrders = await completedOrdersQuery.CountAsync();
        var cancelledOrders = await cancelledOrdersQuery.CountAsync();

        var totalRevenue = await paidOrdersQuery.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        var totalDiscount = await paidOrdersQuery.SumAsync(o => (decimal?)o.DiscountAmount) ?? 0m;

        var dailyUsageRaw = await ordersQuery
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month, o.CreatedAt.Day })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                g.Key.Day,
                Count = g.Count(),
                Revenue = g.Sum(o => o.TotalAmount)
            })
            .ToListAsync();

        var chartStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-13));
        var chartEndDate = DateOnly.FromDateTime(DateTime.UtcNow);
        var dailyUsage = new List<PromotionReportDailyUsageItem>();
        for (var date = chartStartDate; date <= chartEndDate; date = date.AddDays(1))
        {
            var match = dailyUsageRaw.FirstOrDefault(x =>
                x.Year == date.Year && x.Month == date.Month && x.Day == date.Day);

            dailyUsage.Add(new PromotionReportDailyUsageItem
            {
                Date = date,
                OrdersCount = match?.Count ?? 0,
                Revenue = match?.Revenue ?? 0m
            });
        }

        var topCustomers = await ordersQuery
            .Where(o => o.UserId != Guid.Empty)
            .GroupBy(o => o.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                OrdersCount = g.Count(),
                TotalRevenue = g.Sum(o => o.TotalAmount),
                TotalDiscount = g.Sum(o => o.DiscountAmount),
                Name = g.Select(o => o.User != null && !string.IsNullOrWhiteSpace(o.User.FullName)
                        ? o.User.FullName
                        : o.ShippingName)
                    .FirstOrDefault() ?? "Khách hàng",
                Email = g.Select(o => o.User != null ? o.User.Email : o.ShippingEmail)
                    .FirstOrDefault() ?? string.Empty
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ThenBy(x => x.Name)
            .Take(10)
            .ToListAsync();

        var recentOrders = await ordersQuery
            .OrderByDescending(o => o.CreatedAt)
            .Take(20)
            .Select(o => new PromotionReportOrderItem
            {
                OrderId = o.OrderId,
                OrderNumber = o.OrderNumber,
                CustomerName = o.User != null && !string.IsNullOrWhiteSpace(o.User.FullName)
                    ? o.User.FullName
                    : (!string.IsNullOrWhiteSpace(o.ShippingName) ? o.ShippingName : o.ShippingEmail),
                CustomerEmail = o.User != null ? o.User.Email ?? o.ShippingEmail : o.ShippingEmail,
                TotalAmount = o.TotalAmount,
                DiscountAmount = o.DiscountAmount,
                OrderStatus = GetOrderStatusLabel(o.Status),
                PaymentStatus = GetPaymentStatusLabel(o.PaymentStatus),
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        var status = GetStatusInfo(promotion, now);

        return new PromotionReportViewModel
        {
            PromotionId = promotion.PromotionId,
            Name = promotion.Name,
            Code = promotion.Code,
            Description = promotion.Description,
            Conditions = promotion.Conditions,
            DiscountType = promotion.DiscountType,
            DiscountValue = promotion.DiscountValue,
            MinimumOrderAmount = promotion.MinimumOrderAmount,
            MaxUsage = promotion.MaxUsage,
            UsageCount = promotion.UsageCount,
            IsActive = promotion.IsActive,
            IsForFirstPurchase = promotion.IsForFirstPurchase,
            RequiredCompletedOrders = promotion.RequiredCompletedOrders,
            StartDate = promotion.StartDate,
            EndDate = promotion.EndDate,
            DiscountDescription = GetDiscountDescription(promotion),
            RemainingUsage = promotion.MaxUsage.HasValue ? Math.Max(promotion.MaxUsage.Value - promotion.UsageCount, 0) : null,
            StatusLabel = status.Label,
            StatusBadgeClass = status.BadgeClass,
            TotalOrders = totalOrders,
            PaidOrders = paidOrders,
            CompletedOrders = completedOrders,
            CancelledOrders = cancelledOrders,
            TotalRevenue = totalRevenue,
            TotalDiscountGiven = totalDiscount,
            DailyUsage = dailyUsage,
            TopCustomers = topCustomers.Select(x => new PromotionReportCustomerItem
            {
                UserId = x.UserId,
                CustomerName = x.Name,
                CustomerEmail = x.Email,
                OrdersCount = x.OrdersCount,
                TotalRevenue = x.TotalRevenue,
                TotalDiscount = x.TotalDiscount
            }).ToList(),
            RecentOrders = recentOrders
        };
    }

    private async Task<bool> ValidatePromotionAsync(PromotionUpsertViewModel model, Promotion? existing)
    {
        if (model.StartDate >= model.EndDate)
        {
            ModelState.AddModelError(nameof(model.EndDate), "Thời gian kết thúc phải sau thời gian bắt đầu.");
        }

        if (model.DiscountType == PromotionDiscountType.Percentage &&
            (model.DiscountValue <= 0 || model.DiscountValue > 100))
        {
            ModelState.AddModelError(nameof(model.DiscountValue), "Khuyến mãi phần trăm phải nằm trong khoảng 0 - 100.");
        }

        if (model.DiscountType == PromotionDiscountType.FixedAmount && model.DiscountValue <= 0)
        {
            ModelState.AddModelError(nameof(model.DiscountValue), "Giá trị giảm tiền phải lớn hơn 0.");
        }

        if (model.DiscountType == PromotionDiscountType.FreeShipping)
        {
            model.DiscountValue = 0;
        }

        if (model.RequiredCompletedOrders.HasValue && model.RequiredCompletedOrders < 0)
        {
            ModelState.AddModelError(nameof(model.RequiredCompletedOrders), "Số đơn hàng yêu cầu phải lớn hơn hoặc bằng 0.");
        }

        var normalizedCode = model.Code?.Trim().ToUpperInvariant() ?? string.Empty;
        var existingCode = await _context.Promotions
            .AsNoTracking()
            .Where(p => p.Code == normalizedCode && !p.IsDeleted)
            .FirstOrDefaultAsync();

        if (existingCode != null && (existing == null || existingCode.PromotionId != existing.PromotionId))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã khuyến mãi đã tồn tại.");
        }

        return ModelState.IsValid;
    }

    private static IEnumerable<SelectListItem> BuildDiscountTypeSelectList(PromotionDiscountType selected)
    {
        return Enum.GetValues<PromotionDiscountType>()
            .Select(value => new SelectListItem
            {
                Value = value.ToString(),
                Text = value switch
                {
                    PromotionDiscountType.Percentage => "Giảm theo phần trăm (%)",
                    PromotionDiscountType.FixedAmount => "Giảm theo số tiền (VNĐ)",
                    PromotionDiscountType.FreeShipping => "Miễn phí vận chuyển",
                    _ => value.ToString()
                },
                Selected = value == selected
            })
            .ToList();
    }

    private PromotionListItemViewModel MapToListItem(Promotion promotion, DateTimeOffset now)
    {
        var status = GetStatusInfo(promotion, now);

        return new PromotionListItemViewModel
        {
            PromotionId = promotion.PromotionId,
            Name = promotion.Name,
            Code = promotion.Code,
            DiscountType = promotion.DiscountType,
            DiscountValue = promotion.DiscountValue,
            MinimumOrderAmount = promotion.MinimumOrderAmount,
            MaxUsage = promotion.MaxUsage,
            UsageCount = promotion.UsageCount,
            IsActive = promotion.IsActive,
            IsDeleted = promotion.IsDeleted,
            IsForFirstPurchase = promotion.IsForFirstPurchase,
            RequiredCompletedOrders = promotion.RequiredCompletedOrders,
            StartDate = promotion.StartDate,
            EndDate = promotion.EndDate,
            DiscountDescription = GetDiscountDescription(promotion),
            StatusLabel = status.Label,
            StatusBadgeClass = status.BadgeClass,
            RemainingUsage = promotion.MaxUsage.HasValue ? Math.Max(promotion.MaxUsage.Value - promotion.UsageCount, 0) : null,
            IsLiveNow = status.IsLiveNow,
            IsUpcoming = status.IsUpcoming,
            IsExpired = status.IsExpired
        };
    }

    private static string GetDiscountDescription(Promotion promotion)
    {
        return promotion.DiscountType switch
        {
            PromotionDiscountType.Percentage => $"Giảm {promotion.DiscountValue:#0} %",
            PromotionDiscountType.FixedAmount => $"Giảm {promotion.DiscountValue:N0}₫",
            PromotionDiscountType.FreeShipping => "Miễn phí vận chuyển",
            _ => "Khuyến mãi"
        };
    }

    private static (string Label, string BadgeClass, bool IsLiveNow, bool IsUpcoming, bool IsExpired) GetStatusInfo(Promotion promotion, DateTimeOffset now)
    {
        if (promotion.IsDeleted)
        {
            return ("Đã xóa", "bg-slate-100 text-slate-500", false, false, false);
        }

        var isExpired = promotion.EndDate < now;
        var isUpcoming = promotion.StartDate > now;
        var isLive = promotion.IsActive && !isExpired && !isUpcoming;

        if (isLive)
        {
            return ("Đang diễn ra", "bg-emerald-100 text-emerald-600", true, false, false);
        }

        if (isUpcoming)
        {
            return ("Sắp diễn ra", "bg-blue-100 text-blue-600", false, true, false);
        }

        if (isExpired)
        {
            return ("Đã kết thúc", "bg-slate-100 text-slate-500", false, false, true);
        }

        if (!promotion.IsActive)
        {
            return ("Tạm dừng", "bg-amber-100 text-amber-600", false, false, false);
        }

        return ("Không xác định", "bg-slate-100 text-slate-500", false, false, false);
    }

    private static string GetOrderStatusLabel(OrderStatus status) =>
        status switch
        {
            OrderStatus.Pending => "Chờ xác nhận",
            OrderStatus.Confirmed => "Đã xác nhận",
            OrderStatus.Preparing => "Đang chuẩn bị",
            OrderStatus.Shipping => "Đang giao",
            OrderStatus.Delivered => "Đã giao",
            OrderStatus.Completed => "Hoàn tất",
            OrderStatus.Cancelled => "Đã hủy",
            _ => status.ToString()
        };

    private static string GetPaymentStatusLabel(PaymentStatus status) =>
        status switch
        {
            PaymentStatus.Pending => "Chưa thanh toán",
            PaymentStatus.Paid => "Đã thanh toán",
            PaymentStatus.Failed => "Thanh toán lỗi",
            PaymentStatus.Refunded => "Đã hoàn tiền",
            _ => status.ToString()
        };

    private Guid? GetCurrentUserId()
    {
        var identifier = User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(identifier, out var guid) ? guid : null;
    }

    private static decimal SanitizeDecimal(decimal value) =>
        Math.Round(value, 0, MidpointRounding.AwayFromZero);

    private static decimal? NormalizeNullableDecimal(decimal? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        var normalized = SanitizeDecimal(value.Value);
        return normalized <= 0 ? null : normalized;
    }
}
