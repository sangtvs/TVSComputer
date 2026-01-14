using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Dashboard;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ShopDbContext _context;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(ShopDbContext context, ILogger<DashboardController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Dashboard";
        ViewData["Breadcrumb"] = "Dashboard";

        var now = DateTimeOffset.UtcNow;
        var last24h = now.AddHours(-24);
        var previous24hStart = now.AddHours(-48);
        var previous24hEnd = last24h;
        var weekStart = now.AddDays(-7);
        var chartStartDateUtc = DateTime.UtcNow.Date.AddDays(-13);
        var chartStartOffset = new DateTimeOffset(chartStartDateUtc, TimeSpan.Zero);

        var revenueLast24h = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted && o.PaymentStatus == PaymentStatus.Paid && (o.CompletedAt ?? o.CreatedAt) >= last24h)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var revenuePrevious24h = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted && o.PaymentStatus == PaymentStatus.Paid)
            .Where(o => (o.CompletedAt ?? o.CreatedAt) >= previous24hStart && (o.CompletedAt ?? o.CreatedAt) < previous24hEnd)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        decimal revenueChangePercentage = 0m;
        if (revenuePrevious24h == 0 && revenueLast24h > 0)
        {
            revenueChangePercentage = 100m;
        }
        else if (revenuePrevious24h > 0)
        {
            revenueChangePercentage = Math.Round(((revenueLast24h - revenuePrevious24h) / revenuePrevious24h) * 100m, 2, MidpointRounding.AwayFromZero);
        }

        var processingStatuses = new[]
        {
            OrderStatus.Pending,
            OrderStatus.Confirmed,
            OrderStatus.Preparing,
            OrderStatus.Shipping
        };

        var processingOrders = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted && processingStatuses.Contains(o.Status))
            .CountAsync();

        var vnPayFailedStart = now.AddDays(-7);
        var failedVnPay = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted && o.PaymentMethod == PaymentMethod.VnPay && o.PaymentStatus == PaymentStatus.Failed)
            .Where(o => (o.UpdatedAt ?? o.CreatedAt) >= vnPayFailedStart)
            .CountAsync();

        var adminRoleId = await _context.Roles
            .Where(r => r.Name == "Admin")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var newCustomersThisWeekQuery = _context.Users.AsNoTracking()
            .Where(u => u.CreatedAt >= weekStart);

        if (adminRoleId != Guid.Empty)
        {
            newCustomersThisWeekQuery = newCustomersThisWeekQuery
                .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId));
        }

        var newCustomersThisWeek = await newCustomersThisWeekQuery.CountAsync();

        var chartOrderData = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted && o.PaymentStatus == PaymentStatus.Paid)
            .Where(o => (o.CompletedAt ?? o.CreatedAt) >= chartStartOffset)
            .Select(o => new { Timestamp = o.CompletedAt ?? o.CreatedAt, o.TotalAmount })
            .ToListAsync();

        var revenueByDay = chartOrderData
            .GroupBy(o => o.Timestamp.UtcDateTime.Date)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.TotalAmount));

        var dailyRevenue = Enumerable.Range(0, 14)
            .Select(offset => chartStartDateUtc.AddDays(offset))
            .Select(dateUtc =>
            {
                revenueByDay.TryGetValue(dateUtc, out var amount);
                var localDate = DateTime.SpecifyKind(dateUtc, DateTimeKind.Utc).ToLocalTime().Date;
                return new DailyRevenuePoint(localDate, amount);
            })
            .ToList();

        var statusCounts = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted)
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var statusDistribution = statusCounts
            .Select(item => new OrderStatusDistributionItem
            {
                Label = GetOrderStatusInfo(item.Status).Label,
                Count = item.Count,
                BadgeClass = GetOrderStatusInfo(item.Status).BadgeClass
            })
            .OrderByDescending(item => item.Count)
            .ToList();

        var recentOrders = await _context.Orders.AsNoTracking()
            .Where(o => !o.IsDeleted)
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .ToListAsync();

        var recentOrderItems = recentOrders
            .Select(o => new RecentOrderItem
            {
                OrderId = o.OrderId,
                OrderNumber = o.OrderNumber,
                CreatedAt = o.CreatedAt,
                CustomerName = !string.IsNullOrWhiteSpace(o.ShippingName) ? o.ShippingName : o.User?.FullName ?? "Khách hàng",
                CustomerEmail = !string.IsNullOrWhiteSpace(o.ShippingEmail) ? o.ShippingEmail : o.User?.Email ?? string.Empty,
                StatusLabel = GetOrderStatusInfo(o.Status).Label,
                StatusBadgeClass = GetOrderStatusInfo(o.Status).BadgeClass,
                PaymentStatusLabel = GetPaymentStatusInfo(o.PaymentStatus).Label,
                PaymentStatusBadgeClass = GetPaymentStatusInfo(o.PaymentStatus).BadgeClass,
                TotalAmount = o.TotalAmount,
                ProductSummaries = o.Items
                    .OrderByDescending(i => i.CreatedAt)
                    .Select(i => $"{i.ProductName} ×{i.Quantity}")
                    .Take(3)
                    .ToList()
            })
            .ToList();

        var recentReviews = await _context.Reviews.AsNoTracking()
            .Where(r => !r.IsDeleted)
            .Include(r => r.User)
            .Include(r => r.Product)
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .ToListAsync();

        var recentReviewItems = recentReviews
            .Select(r => new RecentReviewItem
            {
                ReviewId = r.ReviewId,
                ProductName = r.Product?.Name ?? "Sản phẩm",
                CustomerName = r.User?.FullName ?? r.User?.Email ?? "Khách hàng",
                Rating = r.Rating,
                Title = r.Title,
                Content = r.Content,
                CreatedAt = r.CreatedAt
            })
            .ToList();

        var openTickets = await _context.OrderSupportTickets.AsNoTracking()
            .Where(t => !t.IsDeleted && (string.IsNullOrWhiteSpace(t.Status) || !t.Status.ToLower().Contains("closed")))
            .OrderByDescending(t => t.CreatedAt)
            .Take(5)
            .ToListAsync();

        var openTicketItems = openTickets
            .Select(t => new OpenTicketItem
            {
                TicketId = t.OrderSupportTicketId,
                OrderNumber = t.OrderNumber,
                Subject = t.Subject,
                Status = string.IsNullOrWhiteSpace(t.Status) ? "Open" : t.Status,
                StatusBadgeClass = GetTicketStatusClass(t.Status),
                CreatedAt = t.CreatedAt
            })
            .ToList();

        var viewModel = new AdminDashboardViewModel
        {
            RevenueLast24Hours = revenueLast24h,
            RevenuePrevious24Hours = revenuePrevious24h,
            RevenueChangePercentage = revenueChangePercentage,
            ProcessingOrders = processingOrders,
            FailedVnPayPayments = failedVnPay,
            NewCustomersThisWeek = newCustomersThisWeek,
            DailyRevenue = dailyRevenue,
            OrderStatusDistribution = statusDistribution,
            RecentOrders = recentOrderItems,
            RecentReviews = recentReviewItems,
            OpenTickets = openTicketItems
        };

        return View(viewModel);
    }

    private static (string Label, string BadgeClass) GetOrderStatusInfo(OrderStatus status) => status switch
    {
        OrderStatus.Pending => ("Chờ xác nhận", "bg-amber-100 text-amber-700"),
        OrderStatus.Confirmed => ("Đã xác nhận", "bg-blue-100 text-blue-700"),
        OrderStatus.Preparing => ("Đang chuẩn bị", "bg-indigo-100 text-indigo-700"),
        OrderStatus.Shipping => ("Đang giao", "bg-cyan-100 text-cyan-700"),
        OrderStatus.Delivered => ("Đã giao", "bg-emerald-100 text-emerald-700"),
        OrderStatus.Completed => ("Hoàn tất", "bg-green-100 text-green-700"),
        OrderStatus.Cancelled => ("Đã hủy", "bg-rose-100 text-rose-700"),
        _ => ("Không xác định", "bg-slate-100 text-slate-600")
    };

    private static (string Label, string BadgeClass) GetPaymentStatusInfo(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => ("Chưa thanh toán", "bg-amber-100 text-amber-700"),
        PaymentStatus.Paid => ("Đã thanh toán", "bg-green-100 text-green-700"),
        PaymentStatus.Failed => ("Thất bại", "bg-rose-100 text-rose-700"),
        PaymentStatus.Refunded => ("Đã hoàn tiền", "bg-blue-100 text-blue-700"),
        _ => ("Đang xử lý", "bg-slate-100 text-slate-600")
    };

    private static string GetTicketStatusClass(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return "bg-amber-100 text-amber-700";
        }

        var normalized = status.Trim().ToLowerInvariant();
        return normalized switch
        {
            "open" => "bg-amber-100 text-amber-700",
            "in progress" => "bg-blue-100 text-blue-700",
            "pending" => "bg-slate-100 text-slate-600",
            _ => "bg-emerald-100 text-emerald-700"
        };
    }
}

