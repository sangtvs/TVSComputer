using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Reports;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly ShopDbContext _context;

    public ReportsController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Revenue()
    {
        ViewData["Title"] = "Báo cáo doanh thu";
        ViewData["Breadcrumb"] = "Báo cáo doanh thu";

        var model = await BuildRevenueReportAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Products()
    {
        ViewData["Title"] = "Báo cáo sản phẩm";
        ViewData["Breadcrumb"] = "Báo cáo sản phẩm";
        var model = await BuildProductReportAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Customers()
    {
        ViewData["Title"] = "Báo cáo khách hàng";
        ViewData["Breadcrumb"] = "Báo cáo khách hàng";
        var model = await BuildCustomerReportAsync();
        return View(model);
    }

    private async Task<RevenueReportViewModel> BuildRevenueReportAsync()
    {
        var now = DateTimeOffset.UtcNow;
        var last24Hours = now.AddHours(-24);
        var last7Days = now.AddDays(-7);
        var last30Days = now.AddDays(-30);
        var startOfMonth = new DateTimeOffset(new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc));

        var paidOrdersQuery = _context.Orders
            .AsNoTracking()
            .Where(o => o.PaymentStatus == PaymentStatus.Paid && o.Status != OrderStatus.Cancelled);

        var revenueLast24Hours = await paidOrdersQuery
            .Where(o => o.CreatedAt >= last24Hours)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var revenueLast7Days = await paidOrdersQuery
            .Where(o => o.CreatedAt >= last7Days)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var revenueCurrentMonth = await paidOrdersQuery
            .Where(o => o.CreatedAt >= startOfMonth)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        var processingStatuses = new[] { OrderStatus.Pending, OrderStatus.Confirmed };
        var processingOrdersCount = await _context.Orders
            .AsNoTracking()
            .Where(o => processingStatuses.Contains(o.Status) && o.PaymentStatus == PaymentStatus.Paid)
            .CountAsync();

        var failedVnPayPaymentsCount = await _context.Orders
            .AsNoTracking()
            .Where(o => o.PaymentMethod == PaymentMethod.VnPay &&
                        o.PaymentStatus == PaymentStatus.Failed &&
                        o.CreatedAt >= last7Days)
            .CountAsync();

        var newCustomersLast7Days = await _context.Users
            .AsNoTracking()
            .Where(u => u.CreatedAt >= last7Days && u.IsActive)
            .CountAsync();

        var chartStartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-13));
        var chartEndDate = DateOnly.FromDateTime(DateTime.UtcNow);
        var chartStartDateTimeUtc = new DateTimeOffset(chartStartDate.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var chartDataRaw = await _context.Orders
            .AsNoTracking()
            .Where(o => o.PaymentStatus == PaymentStatus.Paid &&
                        o.Status == OrderStatus.Completed &&
                        o.CreatedAt >= chartStartDateTimeUtc)
            .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month, o.CreatedAt.Day })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                g.Key.Day,
                Total = g.Sum(o => o.TotalAmount)
            })
            .ToListAsync();

        var revenueSeries = new List<DailyRevenuePoint>();
        for (var date = chartStartDate; date <= chartEndDate; date = date.AddDays(1))
        {
            var match = chartDataRaw.FirstOrDefault(x => x.Year == date.Year && x.Month == date.Month && x.Day == date.Day);
            revenueSeries.Add(new DailyRevenuePoint
            {
                Date = date,
                Total = match?.Total ?? 0m
            });
        }

        var statusDistributionRaw = await _context.Orders
            .AsNoTracking()
            .Where(o => o.CreatedAt >= last30Days)
            .GroupBy(o => o.Status)
            .Select(g => new
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var statusDistribution = statusDistributionRaw
            .Select(item => new OrderStatusDistributionItem
            {
                Status = GetOrderStatusLabel(item.Status),
                Count = item.Count
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        var recentOrders = await _context.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .Select(o => new OrderSummaryItem
            {
                OrderId = o.OrderId,
                OrderNumber = o.OrderNumber,
                CustomerName = o.User != null && !string.IsNullOrWhiteSpace(o.User.FullName)
                    ? o.User.FullName
                    : (!string.IsNullOrWhiteSpace(o.ShippingName) ? o.ShippingName : o.ShippingEmail),
                TotalAmount = o.TotalAmount,
                OrderStatus = GetOrderStatusLabel(o.Status),
                PaymentStatus = GetPaymentStatusLabel(o.PaymentStatus),
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        var recentReviews = await _context.Reviews
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .Select(r => new ReviewSummaryItem
            {
                ReviewId = r.ReviewId,
                ProductName = r.Product != null ? r.Product.Name : "Sản phẩm",
                CustomerName = r.User != null && !string.IsNullOrWhiteSpace(r.User.FullName)
                    ? r.User.FullName
                    : r.User != null ? r.User.Email ?? "Khách hàng" : "Khách hàng",
                Rating = r.Rating,
                ContentPreview = string.IsNullOrWhiteSpace(r.Content)
                    ? "(Không có nội dung)"
                    : Truncate(r.Content, 120),
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        var openTickets = await _context.OrderSupportTickets
            .AsNoTracking()
            .Where(t => string.IsNullOrEmpty(t.Status) || t.Status != "Closed")
            .OrderByDescending(t => t.CreatedAt)
            .Take(5)
            .Select(t => new SupportTicketSummaryItem
            {
                TicketId = t.OrderSupportTicketId,
                OrderNumber = string.IsNullOrWhiteSpace(t.OrderNumber) ? "N/A" : t.OrderNumber,
                Subject = t.Subject,
                Status = GetTicketStatusLabel(t.Status),
                TicketType = GetTicketTypeLabel(t.TicketType),
                CreatedAt = t.CreatedAt
            })
            .ToListAsync();

        return new RevenueReportViewModel
        {
            RevenueLast24Hours = revenueLast24Hours,
            RevenueLast7Days = revenueLast7Days,
            RevenueCurrentMonth = revenueCurrentMonth,
            ProcessingOrdersCount = processingOrdersCount,
            FailedVnPayPaymentsCount = failedVnPayPaymentsCount,
            NewCustomersLast7Days = newCustomersLast7Days,
            DailyRevenue = revenueSeries,
            OrderStatusDistribution = statusDistribution,
            RecentOrders = recentOrders,
            RecentReviews = recentReviews,
            OpenTickets = openTickets
        };
    }

    private async Task<ProductReportViewModel> BuildProductReportAsync()
    {
        var now = DateTimeOffset.UtcNow;
        var periodStart = now.AddDays(-30);

        var orderItemsQuery = _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order != null &&
                         oi.Order.PaymentStatus == PaymentStatus.Paid &&
                         oi.Order.Status == OrderStatus.Completed &&
                         oi.Order.CreatedAt >= periodStart);

        var salesAggregates = await orderItemsQuery
            .GroupBy(oi => oi.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.TotalPrice)
            })
            .ToListAsync();

        var topSellingRaw = salesAggregates
            .OrderByDescending(x => x.Quantity)
            .Take(10)
            .ToList();

        var topRevenueRaw = salesAggregates
            .OrderByDescending(x => x.Revenue)
            .Take(10)
            .ToList();

        var aggregatedProductIds = topSellingRaw
            .Concat(topRevenueRaw)
            .Select(x => x.ProductId)
            .Distinct()
            .ToList();

        var aggregatedProductsLookup = new Dictionary<Guid, ProductLookupInfo>();
        if (aggregatedProductIds.Any())
        {
            aggregatedProductsLookup = await _context.Products
                .AsNoTracking()
                .Where(p => aggregatedProductIds.Contains(p.ProductId))
                .Select(p => new ProductLookupInfo
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Sku = p.Sku,
                    CategoryName = p.Category != null ? p.Category.Name : null,
                    BrandName = p.Brand != null ? p.Brand.Name : null
                })
                .ToDictionaryAsync(x => x.ProductId);
        }

        var topSellingProducts = topSellingRaw.Select(item =>
        {
            aggregatedProductsLookup.TryGetValue(item.ProductId, out var info);
            return new ProductSalesSummary
            {
                ProductId = item.ProductId,
                ProductName = info?.Name ?? "Sản phẩm",
                ProductSku = info?.Sku ?? string.Empty,
                CategoryName = info?.CategoryName,
                BrandName = info?.BrandName,
                QuantitySold = item.Quantity,
                TotalRevenue = item.Revenue
            };
        }).ToList();

        var topRevenueProducts = topRevenueRaw.Select(item =>
        {
            aggregatedProductsLookup.TryGetValue(item.ProductId, out var info);
            return new ProductSalesSummary
            {
                ProductId = item.ProductId,
                ProductName = info?.Name ?? "Sản phẩm",
                ProductSku = info?.Sku ?? string.Empty,
                CategoryName = info?.CategoryName,
                BrandName = info?.BrandName,
                QuantitySold = item.Quantity,
                TotalRevenue = item.Revenue
            };
        }).ToList();

        var topRatedProducts = await _context.Products
            .AsNoTracking()
            .Where(p => p.TotalReviews > 0)
            .OrderByDescending(p => p.AverageRating)
            .ThenByDescending(p => p.TotalReviews)
            .Take(10)
            .Select(p => new ProductRatingSummary
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                ProductSku = p.Sku,
                CategoryName = p.Category != null ? p.Category.Name : null,
                BrandName = p.Brand != null ? p.Brand.Name : null,
                AverageRating = p.AverageRating,
                TotalReviews = p.TotalReviews
            })
            .ToListAsync();

        var lowStockProducts = await _context.Products
            .AsNoTracking()
            .Where(p => p.StockQty <= p.LowStockThreshold)
            .OrderBy(p => p.StockQty)
            .ThenBy(p => p.Name)
            .Take(10)
            .Select(p => new ProductInventorySummary
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                ProductSku = p.Sku,
                CategoryName = p.Category != null ? p.Category.Name : null,
                BrandName = p.Brand != null ? p.Brand.Name : null,
                StockQty = p.StockQty,
                LowStockThreshold = p.LowStockThreshold,
                UnitPrice = p.PriceSell
            })
            .ToListAsync();

        var highStockProducts = await _context.Products
            .AsNoTracking()
            .Where(p => p.StockQty >= (p.LowStockThreshold > 0 ? p.LowStockThreshold * 3 : 50))
            .OrderByDescending(p => p.StockQty)
            .ThenBy(p => p.Name)
            .Take(10)
            .Select(p => new ProductInventorySummary
            {
                ProductId = p.ProductId,
                ProductName = p.Name,
                ProductSku = p.Sku,
                CategoryName = p.Category != null ? p.Category.Name : null,
                BrandName = p.Brand != null ? p.Brand.Name : null,
                StockQty = p.StockQty,
                LowStockThreshold = p.LowStockThreshold,
                UnitPrice = p.PriceSell
            })
            .ToListAsync();

        var totalProducts = await _context.Products.AsNoTracking().CountAsync();
        var productsWithLowStock = await _context.Products.AsNoTracking().CountAsync(p => p.StockQty <= p.LowStockThreshold);
        var productsOutOfStock = await _context.Products.AsNoTracking().CountAsync(p => p.StockQty <= 0);
        var totalInventoryValue = await _context.Products.AsNoTracking()
            .SumAsync(p => (decimal?)p.PriceSell * p.StockQty) ?? 0m;

        return new ProductReportViewModel
        {
            TotalProducts = totalProducts,
            ProductsWithLowStock = productsWithLowStock,
            ProductsOutOfStock = productsOutOfStock,
            TotalInventoryValue = totalInventoryValue,
            TopSellingProducts = topSellingProducts,
            TopRevenueProducts = topRevenueProducts,
            TopRatedProducts = topRatedProducts,
            LowStockProducts = lowStockProducts,
            HighStockProducts = highStockProducts
        };
    }

    private async Task<CustomerReportViewModel> BuildCustomerReportAsync()
    {
        var now = DateTimeOffset.UtcNow;
        var last30Days = now.AddDays(-30);
        var inactivityThreshold = now.AddMonths(-6);

        var paidOrdersQuery = _context.Orders
            .AsNoTracking()
            .Where(o => o.PaymentStatus == PaymentStatus.Paid && o.Status != OrderStatus.Cancelled);

        var totalRevenue = await paidOrdersQuery.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        var totalOrders = await paidOrdersQuery.CountAsync();
        var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0m;

        var totalCustomers = await _context.Users.AsNoTracking().CountAsync(u => u.IsActive);
        var newCustomersLast30Days = await _context.Users.AsNoTracking()
            .CountAsync(u => u.IsActive && u.CreatedAt >= last30Days);

        var returningCustomersCount = await paidOrdersQuery
            .Where(o => o.UserId != Guid.Empty)
            .GroupBy(o => o.UserId)
            .CountAsync(g => g.Count() >= 2);

        var activeCustomersLast30Days = await paidOrdersQuery
            .Where(o => o.UserId != Guid.Empty && o.CreatedAt >= last30Days)
            .Select(o => o.UserId)
            .Distinct()
            .CountAsync();

        var orderInfoLookup = await paidOrdersQuery
            .Where(o => o.UserId != Guid.Empty)
            .GroupBy(o => o.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                OrdersCount = g.Count(),
                TotalSpent = g.Sum(o => o.TotalAmount),
                LastOrderAt = g.Max(o => o.CreatedAt)
            })
            .ToDictionaryAsync(x => x.UserId, x => new
            {
                x.OrdersCount,
                x.TotalSpent,
                x.LastOrderAt
            });

        var topCustomersBySpending = orderInfoLookup
            .OrderByDescending(kvp => kvp.Value.TotalSpent)
            .Take(10)
            .Select(kvp => kvp.Key)
            .ToList();

        var topCustomerUsers = new Dictionary<Guid, CustomerLookupInfo>();
        if (topCustomersBySpending.Any())
        {
            topCustomerUsers = await _context.Users
                .AsNoTracking()
                .Where(u => topCustomersBySpending.Contains(u.Id))
                .Select(u => new CustomerLookupInfo
                {
                    UserId = u.Id,
                    Name = string.IsNullOrWhiteSpace(u.FullName) ? (u.Email ?? "Khách hàng") : u.FullName,
                    Email = u.Email ?? string.Empty
                })
                .ToDictionaryAsync(x => x.UserId);
        }

        var topCustomers = topCustomersBySpending
            .Select(userId =>
            {
                topCustomerUsers.TryGetValue(userId, out var userInfo);
                var info = orderInfoLookup[userId];
                return new CustomerSpendingSummary
                {
                    UserId = userId,
                    CustomerName = userInfo?.Name ?? "Khách hàng",
                    CustomerEmail = userInfo?.Email ?? string.Empty,
                    TotalSpent = info.TotalSpent,
                    OrdersCount = info.OrdersCount,
                    LastOrderAt = info.LastOrderAt
                };
            })
            .ToList();

        var newestCustomers = await _context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .Take(10)
            .Select(u => new CustomerRecentSummary
            {
                UserId = u.Id,
                CustomerName = string.IsNullOrWhiteSpace(u.FullName) ? (u.Email ?? "Khách hàng") : u.FullName,
                CustomerEmail = u.Email ?? string.Empty,
                CreatedAt = u.CreatedAt,
                HasPlacedOrder = false
            })
            .ToListAsync();

        foreach (var customer in newestCustomers)
        {
            customer.HasPlacedOrder = orderInfoLookup.ContainsKey(customer.UserId);
        }

        var inactiveCandidates = await _context.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .Select(u => new
            {
                u.Id,
                Name = string.IsNullOrWhiteSpace(u.FullName) ? (u.Email ?? "Khách hàng") : u.FullName,
                Email = u.Email ?? string.Empty
            })
            .ToListAsync();

        var inactiveCustomers = inactiveCandidates
            .Select(u =>
            {
                orderInfoLookup.TryGetValue(u.Id, out var info);
                return new CustomerChurnSummary
                {
                    UserId = u.Id,
                    CustomerName = u.Name,
                    CustomerEmail = u.Email,
                    LastOrderAt = info?.LastOrderAt,
                    CompletedOrders = info?.OrdersCount ?? 0
                };
            })
            .Where(c => c.LastOrderAt == null || c.LastOrderAt < inactivityThreshold)
            .OrderBy(c => c.LastOrderAt ?? DateTimeOffset.MinValue)
            .ThenBy(c => c.CustomerName)
            .Take(10)
            .ToList();

        var provinceDistribution = await paidOrdersQuery
            .Where(o => !string.IsNullOrWhiteSpace(o.ShippingProvince) && o.CreatedAt >= last30Days)
            .GroupBy(o => o.ShippingProvince!)
            .Select(g => new ProvinceDistributionItem
            {
                Province = g.Key,
                OrdersCount = g.Count(),
                TotalRevenue = g.Sum(o => o.TotalAmount)
            })
            .OrderByDescending(x => x.OrdersCount)
            .ThenBy(x => x.Province)
            .Take(10)
            .ToListAsync();

        return new CustomerReportViewModel
        {
            TotalCustomers = totalCustomers,
            NewCustomersLast30Days = newCustomersLast30Days,
            ActiveCustomersLast30Days = activeCustomersLast30Days,
            ReturningCustomersCount = returningCustomersCount,
            TotalRevenue = totalRevenue,
            AverageOrderValue = averageOrderValue,
            TopCustomersBySpending = topCustomers,
            NewestCustomers = newestCustomers,
            InactiveCustomers = inactiveCustomers,
            ProvinceDistribution = provinceDistribution
        };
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

    private static string GetTicketTypeLabel(OrderTicketType type) =>
        type switch
        {
            OrderTicketType.Cancellation => "Yêu cầu hủy đơn",
            OrderTicketType.Support => "Hỗ trợ khác",
            _ => type.ToString()
        };

    private static string GetTicketStatusLabel(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return "Đang mở";
        }

        return status.ToLowerInvariant() switch
        {
            "open" => "Đang mở",
            "inprogress" => "Đang xử lý",
            "resolved" => "Đã xử lý",
            "closed" => "Đã đóng",
            _ => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(status.ToLowerInvariant())
        };
    }

    private static string Truncate(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
        {
            return value;
        }

        return value[..maxLength] + "…";
    }

    private sealed class ProductLookupInfo
    {
        public Guid ProductId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Sku { get; init; } = string.Empty;
        public string? CategoryName { get; init; }
        public string? BrandName { get; init; }
    }

    private sealed class CustomerLookupInfo
    {
        public Guid UserId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
    }
}

