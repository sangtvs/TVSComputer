using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Orders;
using WebElectrics.Models.Admin.Products;
using WebElectrics.Models.Admin.Search;
using WebElectrics.Models.Admin.Users;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SearchController : Controller
{
    private readonly ShopDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private const int MaxResultsPerCategory = 10;

    public SearchController(ShopDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword)
    {
        ViewData["Title"] = "Kết quả tìm kiếm";
        ViewData["Breadcrumb"] = "Tìm kiếm";
        ViewData["MaxResultsPerCategory"] = MaxResultsPerCategory;

        var model = new AdminSearchViewModel
        {
            Keyword = keyword ?? string.Empty,
            Results = new AdminSearchResultsViewModel()
        };

        if (string.IsNullOrWhiteSpace(keyword))
        {
            return View(model);
        }

        var searchKeyword = keyword.Trim();
        var likePattern = $"%{searchKeyword}%";

        // Tìm kiếm đơn hàng
        var ordersQuery = _context.Orders
            .AsNoTracking()
            .Where(o => !o.IsDeleted)
            .Where(o =>
                EF.Functions.Like(o.OrderNumber, likePattern) ||
                EF.Functions.Like(o.ShippingName, likePattern) ||
                EF.Functions.Like(o.ShippingPhone, likePattern) ||
                EF.Functions.Like(o.ShippingEmail, likePattern));

        var orders = await ordersQuery
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Take(MaxResultsPerCategory)
            .ToListAsync();

        var orderViewModels = orders
            .Select(MapOrderToListItem)
            .ToList();

        // Tìm kiếm sản phẩm
        var productsQuery = _context.Products
            .AsNoTracking()
            .Where(p => !p.IsDeleted)
            .Where(p =>
                p.Name.Contains(searchKeyword) ||
                p.Sku.Contains(searchKeyword));

        var products = await productsQuery
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .OrderByDescending(p => p.CreatedAt)
            .Take(MaxResultsPerCategory)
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

        var productViewModels = products
            .Select(p => MapProductToListItem(p, soldCounts))
            .ToList();

        // Tìm kiếm khách hàng
        var adminRoleId = await _context.Roles
            .AsNoTracking()
            .Where(r => r.NormalizedName == "ADMIN")
            .Select(r => (Guid?)r.Id)
            .FirstOrDefaultAsync() ?? Guid.Empty;

        var usersQuery = _context.Users
            .AsNoTracking()
            .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId))
            .Where(u =>
                (u.FullName != null && u.FullName.Contains(searchKeyword)) ||
                (u.Email != null && u.Email.Contains(searchKeyword)) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(searchKeyword)));

        var users = await usersQuery
            .OrderByDescending(u => u.CreatedAt)
            .Take(MaxResultsPerCategory)
            .ToListAsync();

        var userIds = users.Select(u => u.Id).ToList();
        var orderLookup = new Dictionary<Guid, (int OrderCount, decimal TotalSpent, DateTimeOffset? LastOrderAt)>();

        if (userIds.Count > 0)
        {
            var now = DateTimeOffset.UtcNow;
            var stats = await _context.Orders
                .AsNoTracking()
                .Where(o => userIds.Contains(o.UserId))
                .GroupBy(o => o.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    OrderCount = g.Count(),
                    TotalSpent = g.Where(o => o.PaymentStatus == PaymentStatus.Paid).Sum(o => (decimal?)o.TotalAmount) ?? 0m,
                    LastOrderAt = g.Max(o => (DateTimeOffset?)o.CreatedAt)
                })
                .ToListAsync();

            orderLookup = stats.ToDictionary(x => x.UserId, x => (x.OrderCount, x.TotalSpent, x.LastOrderAt));
        }

        var userViewModels = users.Select(u =>
        {
            orderLookup.TryGetValue(u.Id, out var stats);
            var now = DateTimeOffset.UtcNow;
            var isLocked = u.LockoutEnd != null && u.LockoutEnd > now;
            return new AdminUserListItemViewModel
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                PhoneNumber = u.PhoneNumber,
                EmailConfirmed = u.EmailConfirmed,
                IsLocked = isLocked,
                IsActive = u.IsActive && !isLocked,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt,
                OrderCount = stats.OrderCount,
                TotalSpent = stats.TotalSpent,
                LastOrderAt = stats.LastOrderAt
            };
        }).ToList();

        // Đếm tổng số kết quả
        var totalOrders = await ordersQuery.CountAsync();
        var totalProducts = await productsQuery.CountAsync();
        var totalUsers = await usersQuery.CountAsync();

        model.Results = new AdminSearchResultsViewModel
        {
            Orders = orderViewModels,
            Products = productViewModels,
            Users = userViewModels,
            TotalOrders = totalOrders,
            TotalProducts = totalProducts,
            TotalUsers = totalUsers
        };

        return View(model);
    }

    private static AdminOrderListItemViewModel MapOrderToListItem(Order order)
    {
        var statusInfo = GetStatusInfo(order.Status);
        var paymentInfo = GetPaymentStatusInfo(order.PaymentStatus);
        var paymentMethodLabel = GetPaymentMethodLabel(order.PaymentMethod);
        var items = order.Items
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new OrderProductSummary(
                i.ProductName,
                string.IsNullOrWhiteSpace(i.ProductThumbnail) ? "/uploads/products/placeholder.svg" : i.ProductThumbnail,
                i.Quantity))
            .ToList();

        var statusOptions = GetStatusOptions(order);

        return new AdminOrderListItemViewModel
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            CreatedAt = order.CreatedAt,
            CustomerName = string.IsNullOrWhiteSpace(order.ShippingName) ? order.User?.FullName ?? "Khách hàng" : order.ShippingName,
            CustomerEmail = string.IsNullOrWhiteSpace(order.ShippingEmail) ? order.User?.Email ?? string.Empty : order.ShippingEmail,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            StatusLabel = statusInfo.Label,
            StatusBadgeClass = statusInfo.BadgeClass,
            PaymentStatus = order.PaymentStatus,
            PaymentStatusLabel = paymentInfo.Label,
            PaymentStatusBadgeClass = paymentInfo.BadgeClass,
            PaymentMethod = order.PaymentMethod,
            PaymentMethodLabel = paymentMethodLabel,
            PromotionCode = order.AppliedPromotionCode,
            Products = items,
            CanChangeStatus = statusOptions.Any(),
            StatusOptions = statusOptions
        };
    }

    private static AdminProductListItemViewModel MapProductToListItem(Product product, IReadOnlyDictionary<Guid, int> soldCounts)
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

    private static (string Label, string BadgeClass) GetStatusInfo(OrderStatus status) => status switch
    {
        OrderStatus.Pending => ("Chờ xử lý", "bg-yellow-100 text-yellow-700"),
        OrderStatus.Confirmed => ("Đã xác nhận", "bg-blue-100 text-blue-700"),
        OrderStatus.Preparing => ("Đang xử lý", "bg-orange-100 text-orange-700"),
        OrderStatus.Shipping => ("Đang giao hàng", "bg-purple-100 text-purple-700"),
        OrderStatus.Delivered => ("Đã giao hàng", "bg-green-100 text-green-700"),
        OrderStatus.Completed => ("Hoàn thành", "bg-emerald-100 text-emerald-700"),
        OrderStatus.Cancelled => ("Đã hủy", "bg-red-100 text-red-700"),
        _ => ("Không xác định", "bg-gray-100 text-gray-600")
    };

    private static (string Label, string BadgeClass) GetPaymentStatusInfo(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => ("Chờ thanh toán", "bg-yellow-100 text-yellow-700"),
        PaymentStatus.Paid => ("Đã thanh toán", "bg-green-100 text-green-700"),
        PaymentStatus.Failed => ("Thanh toán thất bại", "bg-red-100 text-red-700"),
        PaymentStatus.Refunded => ("Đã hoàn tiền", "bg-blue-100 text-blue-700"),
        _ => ("Không xác định", "bg-gray-100 text-gray-600")
    };

    private static string GetPaymentMethodLabel(PaymentMethod method) => method switch
    {
        PaymentMethod.Cod => "Thanh toán khi nhận hàng",
        PaymentMethod.VnPay => "VNPay",
        _ => "Không xác định"
    };

    private static IReadOnlyList<AdminOrderStatusOptionViewModel> GetStatusOptions(Order order)
    {
        var options = new List<AdminOrderStatusOptionViewModel>();
        var currentStatus = order.Status;

        if (currentStatus == OrderStatus.Pending)
        {
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Confirmed, Label = "Xác nhận đơn hàng" });
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Cancelled, Label = "Hủy đơn hàng" });
        }
        else if (currentStatus == OrderStatus.Confirmed)
        {
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Preparing, Label = "Bắt đầu xử lý" });
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Cancelled, Label = "Hủy đơn hàng" });
        }
        else if (currentStatus == OrderStatus.Preparing)
        {
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Shipping, Label = "Giao cho đơn vị vận chuyển" });
        }
        else if (currentStatus == OrderStatus.Shipping)
        {
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Delivered, Label = "Đã giao hàng" });
        }
        else if (currentStatus == OrderStatus.Delivered)
        {
            options.Add(new AdminOrderStatusOptionViewModel { Value = OrderStatus.Completed, Label = "Hoàn thành đơn hàng" });
        }

        return options;
    }
}

