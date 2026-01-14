using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Admin.Common;
using WebElectrics.Models.Admin.Users;
using System.Collections.Generic;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly ShopDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UsersController> _logger;
    private const int PageSize = 10;

    public UsersController(ShopDbContext context, UserManager<ApplicationUser> userManager, ILogger<UsersController> logger)
    {
        _context = context;
        _userManager = userManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string status = AdminUserStatusFilters.All, int page = 1)
    {
        ViewData["Title"] = "Khách hàng";
        ViewData["Breadcrumb"] = "Khách hàng";

        page = Math.Max(1, page);
        var normalizedStatus = string.IsNullOrWhiteSpace(status)
            ? AdminUserStatusFilters.All
            : status.Trim().ToLowerInvariant();

        var adminRoleId = await _context.Roles
            .AsNoTracking()
            .Where(r => r.NormalizedName == "ADMIN")
            .Select(r => (Guid?)r.Id)
            .FirstOrDefaultAsync() ?? Guid.Empty;

        var baseQuery = _context.Users
            .AsNoTracking()
            .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            baseQuery = baseQuery.Where(u =>
                (u.FullName != null && u.FullName.Contains(keyword)) ||
                (u.Email != null && u.Email.Contains(keyword)) ||
                (u.PhoneNumber != null && u.PhoneNumber.Contains(keyword)));
        }

        var now = DateTimeOffset.UtcNow;

        var filteredQuery = normalizedStatus switch
        {
            AdminUserStatusFilters.Active => baseQuery.Where(u => (u.LockoutEnd == null || u.LockoutEnd <= now) && u.IsActive),
            AdminUserStatusFilters.Locked => baseQuery.Where(u => u.LockoutEnd != null && u.LockoutEnd > now),
            _ => baseQuery
        };

        var totalItems = await filteredQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var users = await filteredQuery
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var userIds = users.Select(u => u.Id).ToList();

        var orderLookup = new Dictionary<Guid, (int OrderCount, decimal TotalSpent, DateTimeOffset? LastOrderAt)>();

        if (userIds.Count > 0)
        {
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

        var listItems = users.Select(u =>
        {
            orderLookup.TryGetValue(u.Id, out var stats);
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

        var summaryNow = DateTimeOffset.UtcNow;
        var startOfWeek = summaryNow.AddDays(-7);
        var summaryBase = _context.Users
            .AsNoTracking()
            .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId));

        var summary = new AdminUserSummaryViewModel
        {
            TotalUsers = await summaryBase.CountAsync(),
            ActiveUsers = await summaryBase.Where(u => (u.LockoutEnd == null || u.LockoutEnd <= summaryNow) && u.IsActive).CountAsync(),
            LockedUsers = await summaryBase.Where(u => u.LockoutEnd != null && u.LockoutEnd > summaryNow).CountAsync(),
            NewThisWeek = await summaryBase.Where(u => u.CreatedAt >= startOfWeek).CountAsync()
        };

        var statusOptions = AdminUserStatusFilters.AllOptions
            .Select(option => new SelectListItem
            {
                Value = option.Value,
                Text = option.Label,
                Selected = option.Value == normalizedStatus
            })
            .ToList();

        var viewModel = new AdminUserIndexViewModel
        {
            Filters = new AdminUserFilterViewModel
            {
                Search = search,
                Status = normalizedStatus,
                StatusOptions = statusOptions
            },
            Users = listItems,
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
    public async Task<IActionResult> Detail(Guid id)
    {
        ViewData["Title"] = "Chi tiết khách hàng";
        ViewData["Breadcrumb"] = "Khách hàng";

        var adminRoleId = await _context.Roles
            .AsNoTracking()
            .Where(r => r.NormalizedName == "ADMIN")
            .Select(r => (Guid?)r.Id)
            .FirstOrDefaultAsync() ?? Guid.Empty;

        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Where(u => !_context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId))
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound();
        }

        var now = DateTimeOffset.UtcNow;
        var isLocked = user.LockoutEnd != null && user.LockoutEnd > now;

        var orderStats = await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == id)
            .GroupBy(o => o.UserId)
            .Select(g => new
            {
                OrderCount = g.Count(),
                TotalSpent = g.Where(o => o.PaymentStatus == PaymentStatus.Paid).Sum(o => (decimal?)o.TotalAmount) ?? 0m,
                LastOrderAt = g.Max(o => (DateTimeOffset?)o.CreatedAt)
            })
            .FirstOrDefaultAsync();

        var totalSpent = orderStats?.TotalSpent ?? 0m;
        var orderCount = orderStats?.OrderCount ?? 0;
        var lastOrderAt = orderStats?.LastOrderAt;

        var recentOrders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == id)
            .OrderByDescending(o => o.CreatedAt)
            .Take(6)
            .Select(o => new AdminUserOrderSummaryViewModel
            {
                OrderId = o.OrderId,
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                PaymentStatus = o.PaymentStatus,
                TotalAmount = o.TotalAmount,
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        var recentActivities = await _context.UserActivities
            .AsNoTracking()
            .Where(a => a.UserId == id)
            .OrderByDescending(a => a.CreatedAt)
            .Take(6)
            .Select(a => new AdminUserActivitySummaryViewModel
            {
                ActivityType = a.Action,
                Description = a.MetadataJson ?? string.Empty,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync();

        var detail = new AdminUserDetailViewModel
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            Address = string.IsNullOrWhiteSpace(user.DefaultShippingAddress) ? user.Address : user.DefaultShippingAddress,
            AvatarUrl = user.AvatarUrl,
            EmailConfirmed = user.EmailConfirmed,
            IsLocked = isLocked,
            IsActive = user.IsActive && !isLocked,
            TwoFactorEnabled = user.TwoFactorEnabled,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            LastLoginAt = user.LastLoginAt,
            FailedLoginCount = user.AccessFailedCount,
            LockoutEnd = user.LockoutEnd,
            OrderCount = orderCount,
            TotalSpent = totalSpent,
            AverageOrderValue = orderCount > 0 ? totalSpent / orderCount : 0m,
            LastOrderAt = lastOrderAt,
            RecentOrders = recentOrders,
            RecentActivities = recentActivities
        };

        return View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(Guid id, string? returnUrl)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy tài khoản.";
            var redirectMissing = RedirectToLocal(returnUrl);
            if (redirectMissing != null)
            {
                return redirectMissing;
            }

            return RedirectToAction(nameof(Index));
        }

        var isLocked = await _userManager.IsLockedOutAsync(user);
        var now = DateTimeOffset.UtcNow;

        if (isLocked)
        {
            var unlockResult = await _userManager.SetLockoutEndDateAsync(user, now);
            if (!unlockResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Không thể mở khóa tài khoản lúc này.";
                var redirectUnlockFailed = RedirectToLocal(returnUrl);
                if (redirectUnlockFailed != null)
                {
                    return redirectUnlockFailed;
                }

                return RedirectToAction(nameof(Index));
            }

            await _userManager.ResetAccessFailedCountAsync(user);
            user.IsActive = true;
            user.UpdatedAt = now;
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Không thể cập nhật trạng thái tài khoản.";
                var redirectUpdateFailed = RedirectToLocal(returnUrl);
                if (redirectUpdateFailed != null)
                {
                    return redirectUpdateFailed;
                }

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Đã mở khóa tài khoản khách hàng.";
        }
        else
        {
            if (!await _userManager.GetLockoutEnabledAsync(user))
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
            }

            var lockResult = await _userManager.SetLockoutEndDateAsync(user, now.AddYears(50));
            if (!lockResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Không thể khóa tài khoản lúc này.";
                var redirectLockFailed = RedirectToLocal(returnUrl);
                if (redirectLockFailed != null)
                {
                    return redirectLockFailed;
                }

                return RedirectToAction(nameof(Index));
            }

            user.IsActive = false;
            user.UpdatedAt = now;
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Không thể cập nhật trạng thái tài khoản.";
                var redirectUpdateFailed = RedirectToLocal(returnUrl);
                if (redirectUpdateFailed != null)
                {
                    return redirectUpdateFailed;
                }

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Đã khóa tài khoản khách hàng.";
        }

        _logger.LogInformation("User {UserId} lock status toggled. Locked: {IsLocked}", id, !isLocked);

        var redirectSuccess = RedirectToLocal(returnUrl);
        if (redirectSuccess != null)
        {
            return redirectSuccess;
        }

        return RedirectToAction(nameof(Detail), new { id });
    }

    private RedirectResult? RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return null;
    }
}

