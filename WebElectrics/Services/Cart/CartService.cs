using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Cart;

namespace WebElectrics.Services.Cart;

public class CartService : ICartService
{
    private const string SessionCartKey = "TVS.Cart.Key";
    private const string SessionSelectedPromotionKey = "TVS.Cart.SelectedPromotion";
    private const decimal DefaultShippingFee = 50000m;
    private readonly ShopDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<CartService> _logger;

    public CartService(
        ShopDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<CartService> logger)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<CartPageViewModel> GetCartAsync()
    {
        var cart = await EnsureCartAsync(includeItems: true);
        var isAuthenticated = GetCurrentUserId().HasValue;

        var itemViewModels = cart.Items
            .OrderByDescending(i => i.CreatedAt)
            .Select(i =>
            {
                var image = i.Product?.Images
                    .OrderByDescending(img => img.IsPrimary)
                    .ThenBy(img => img.DisplayOrder)
                    .FirstOrDefault();

                return new CartItemViewModel
                {
                    CartItemId = i.CartItemId,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "Sản phẩm",
                    ProductSlug = i.Product?.Slug ?? string.Empty,
                    ThumbnailUrl = image?.ImagePath ?? "/uploads/products/placeholder.svg",
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    StockQuantity = i.Product?.StockQty ?? 0,
                    AvailabilityMessage = BuildAvailabilityMessage(i.Product)
                };
            })
            .ToList();

        return await BuildCartViewModelAsync(itemViewModels, isAuthenticated);
    }

    public async Task<int> GetCartItemsCountAsync()
    {
        var cart = await EnsureCartAsync(includeItems: false);
        return await _context.CartItems
            .Where(ci => ci.CartId == cart.CartId && !ci.IsDeleted)
            .SumAsync(ci => ci.Quantity);
    }

    public async Task AddToCartAsync(Guid productId, int quantity)
    {
        if (quantity <= 0)
        {
            quantity = 1;
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId && !p.IsDeleted);

        if (product == null)
        {
            throw new InvalidOperationException("Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.");
        }

        if (product.StockQty <= 0 || product.AvailabilityStatus == Domain.Enums.ProductAvailabilityStatus.OutOfStock)
        {
            throw new InvalidOperationException("Sản phẩm đã hết hàng.");
        }

        var maxQuantity = product.StockQty;
        quantity = Math.Min(quantity, maxQuantity);

        var cart = await EnsureCartAsync(includeItems: true);

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem == null)
        {
            var cartItem = new CartItem
            {
                CartItemId = Guid.NewGuid(),
                CartId = cart.CartId,
                ProductId = productId,
                UnitPrice = product.PriceSell,
                Quantity = quantity,
                TotalPrice = product.PriceSell * quantity,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await _context.CartItems.AddAsync(cartItem);
        }
        else
        {
            var updatedQuantity = Math.Min(existingItem.Quantity + quantity, maxQuantity);
            existingItem.UnitPrice = product.PriceSell;
            existingItem.Quantity = updatedQuantity;
            existingItem.TotalPrice = existingItem.UnitPrice * existingItem.Quantity;
            existingItem.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task UpdateQuantityAsync(Guid cartItemId, int quantity)
    {
        if (quantity <= 0)
        {
            await RemoveItemAsync(cartItemId);
            return;
        }

        var cart = await EnsureCartAsync(includeItems: false);
        var cartItem = await _context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId && ci.CartId == cart.CartId);

        if (cartItem == null)
        {
            throw new InvalidOperationException("Không tìm thấy sản phẩm trong giỏ hàng.");
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == cartItem.ProductId && !p.IsDeleted);

        if (product == null)
        {
            throw new InvalidOperationException("Sản phẩm đã bị xóa khỏi hệ thống.");
        }

        if (product.StockQty <= 0)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            throw new InvalidOperationException("Sản phẩm đã hết hàng và được xóa khỏi giỏ.");
        }

        var maxQuantity = product.StockQty;

        cartItem.Quantity = Math.Min(quantity, maxQuantity);
        cartItem.UnitPrice = product.PriceSell;
        cartItem.TotalPrice = cartItem.UnitPrice * cartItem.Quantity;
        cartItem.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(Guid cartItemId)
    {
        var cart = await EnsureCartAsync(includeItems: false);

        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId && ci.CartId == cart.CartId);

        if (cartItem == null)
        {
            return;
        }

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
    }

    public async Task ClearCartAsync()
    {
        var cart = await EnsureCartAsync(includeItems: true);

        if (!cart.Items.Any())
        {
            ClearSelectedPromotionCode();
            return;
        }

        _context.CartItems.RemoveRange(cart.Items);
        await _context.SaveChangesAsync();
        ClearSelectedPromotionCode();
    }

    public async Task<CartCouponResult> ApplyCouponAsync(string? couponCode)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
        {
            ClearSelectedPromotionCode();
            return new CartCouponResult(true, "Đã bỏ mã giảm giá.");
        }

        var cartView = await GetCartAsync();
        var option = cartView.AvailableCoupons.FirstOrDefault(c =>
            string.Equals(c.Code, couponCode, StringComparison.OrdinalIgnoreCase));

        if (option == null)
        {
            return new CartCouponResult(false, "Mã giảm giá không khả dụng cho đơn hàng hiện tại.");
        }

        if (option.IsDisabled)
        {
            var reason = option.DisabledReason ?? "Không thể áp dụng mã giảm giá này.";
            return new CartCouponResult(false, reason);
        }

        SetSelectedPromotionCode(option.Code);
        return new CartCouponResult(true, $"Đã áp dụng mã {option.Code}.");
    }

    private async Task<Domain.Entities.Cart> EnsureCartAsync(bool includeItems)
    {
        var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HttpContext không khả dụng.");

        var session = httpContext.Session;
        var cartKey = EnsureSessionCartKey(session);
        var userId = GetCurrentUserId();

        Domain.Entities.Cart? userCart = null;
        Domain.Entities.Cart? sessionCart = null;

        if (userId.HasValue)
        {
            userCart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive);
        }

        sessionCart = await _context.Carts.FirstOrDefaultAsync(c => c.CartKey == cartKey && c.UserId == null && c.IsActive);

        Domain.Entities.Cart? targetCart = null;

        if (userId.HasValue)
        {
            if (userCart != null)
            {
                targetCart = userCart;

                if (sessionCart != null && sessionCart.CartId != userCart.CartId)
                {
                    await MergeCartsAsync(sessionCart, userCart);
                    targetCart = userCart;
                }
            }
            else if (sessionCart != null)
            {
                sessionCart.UserId = userId;
                sessionCart.UpdatedAt = DateTimeOffset.UtcNow;
                targetCart = sessionCart;
                await _context.SaveChangesAsync();
            }
            else
            {
                targetCart = new Domain.Entities.Cart
                {
                    CartId = Guid.NewGuid(),
                    CartKey = cartKey,
                    UserId = userId,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = userId
                };
                await _context.Carts.AddAsync(targetCart);
                await _context.SaveChangesAsync();
            }
        }
        else
        {
            if (sessionCart != null)
            {
                targetCart = sessionCart;
            }
            else
            {
                targetCart = new Domain.Entities.Cart
                {
                    CartId = Guid.NewGuid(),
                    CartKey = cartKey,
                    IsActive = true,
                    CreatedAt = DateTimeOffset.UtcNow
                };
                await _context.Carts.AddAsync(targetCart);
                await _context.SaveChangesAsync();
            }
        }

        if (targetCart is null)
        {
            throw new InvalidOperationException("Không thể khởi tạo giỏ hàng.");
        }

        if (!includeItems)
        {
            return targetCart;
        }

        var cartId = targetCart.CartId;

        return await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p!.Images)
            .FirstAsync(c => c.CartId == cartId);
    }

    private async Task<CartPageViewModel> BuildCartViewModelAsync(
        IReadOnlyCollection<CartItemViewModel> items,
        bool isAuthenticated)
    {
        var subtotal = items.Sum(i => i.TotalPrice);
        var totalItems = items.Sum(i => i.Quantity);
        var userId = GetCurrentUserId();
        var selectedCode = GetSelectedPromotionCode();

        var (options, appliedPromotion) = await BuildCouponOptionsAsync(
            subtotal,
            userId,
            isAuthenticated,
            selectedCode);

        if (appliedPromotion == null && !string.IsNullOrWhiteSpace(selectedCode))
        {
            ClearSelectedPromotionCode();
        }

        var summary = CalculateSummary(subtotal, totalItems, appliedPromotion);

        return new CartPageViewModel
        {
            Items = items.ToList(),
            Summary = summary,
            IsAuthenticated = isAuthenticated,
            AppliedCouponCode = summary.AppliedPromotionCode,
            Message = null,
            AvailableCoupons = options,
            RequiresLoginForCoupons = !isAuthenticated
        };
    }

    private async Task<(IReadOnlyCollection<CartCouponOptionViewModel> Options, Promotion? AppliedPromotion)> BuildCouponOptionsAsync(
        decimal subtotal,
        Guid? userId,
        bool isAuthenticated,
        string? selectedCode)
    {
        var now = DateTimeOffset.UtcNow;

        var promotions = await _context.Promotions
            .AsNoTracking()
            .Where(p => p.IsActive && p.StartDate <= now && p.EndDate >= now)
            .ToListAsync();

        var usedPromotionIds = userId.HasValue
            ? await _context.PromotionRedemptions
                .AsNoTracking()
                .Where(pr => pr.UserId == userId.Value && pr.UsageCount > 0)
                .Select(pr => pr.PromotionId)
                .ToListAsync()
            : new List<Guid>();

        var completedOrderCount = userId.HasValue
            ? await GetCompletedOrdersCountAsync(userId.Value)
            : 0;

        var options = new List<CartCouponOptionViewModel>();
        Promotion? appliedPromotion = null;

        foreach (var promotion in promotions)
        {
            if (promotion.MinimumOrderAmount.HasValue && subtotal < promotion.MinimumOrderAmount.Value)
            {
                continue;
            }

            if (promotion.MaxUsage.HasValue && promotion.UsageCount >= promotion.MaxUsage.Value)
            {
                continue;
            }

            var isDisabled = false;
            string? disabledReason = null;

            if (promotion.IsForFirstPurchase && completedOrderCount > 0)
            {
                if (!isAuthenticated)
                {
                    isDisabled = true;
                    disabledReason = "Đăng nhập để dùng ưu đãi cho đơn đầu tiên.";
                }
                else
                {
                    isDisabled = true;
                    disabledReason = "Ưu đãi này chỉ dành cho đơn đầu tiên.";
                }
            }

            if (promotion.RequiredCompletedOrders.HasValue && completedOrderCount < promotion.RequiredCompletedOrders.Value)
            {
                isDisabled = true;
                disabledReason = $"Cần hoàn tất tối thiểu {promotion.RequiredCompletedOrders.Value} đơn.";
            }

            if (!isAuthenticated && (promotion.IsForFirstPurchase || promotion.RequiredCompletedOrders.HasValue))
            {
                isDisabled = true;
                if (string.IsNullOrWhiteSpace(disabledReason))
                {
                    disabledReason = "Đăng nhập để sử dụng mã.";
                }
            }
            else if (usedPromotionIds.Contains(promotion.PromotionId))
            {
                isDisabled = true;
                disabledReason = "Bạn đã sử dụng mã này.";
            }

            var benefitText = promotion.DiscountType switch
            {
                PromotionDiscountType.Percentage => $"Giảm {promotion.DiscountValue:#0}% giá trị đơn hàng",
                PromotionDiscountType.FixedAmount => $"Giảm {promotion.DiscountValue:N0}₫ trên tổng đơn",
                PromotionDiscountType.FreeShipping => "Miễn phí vận chuyển",
                _ => "Ưu đãi hấp dẫn"
            };

            var savingsPreview = promotion.DiscountType switch
            {
                PromotionDiscountType.Percentage => $"-{CalculateDiscountAmount(promotion, subtotal):N0}₫ (ước tính)",
                PromotionDiscountType.FixedAmount => $"-{Math.Min(promotion.DiscountValue, subtotal):N0}₫",
                PromotionDiscountType.FreeShipping => $"Tiết kiệm {DefaultShippingFee:N0}₫ phí vận chuyển",
                _ => string.Empty
            };

            var isSelected = !string.IsNullOrWhiteSpace(selectedCode) &&
                             string.Equals(selectedCode, promotion.Code, StringComparison.OrdinalIgnoreCase);

            var option = new CartCouponOptionViewModel
            {
                Code = promotion.Code,
                Name = promotion.Name,
                Description = promotion.Conditions ?? string.Empty,
                BenefitText = benefitText,
                SavingsPreview = savingsPreview,
                MinimumOrderAmount = promotion.MinimumOrderAmount,
                IsSelected = isSelected && !isDisabled,
                IsDisabled = isDisabled,
                DisabledReason = disabledReason,
                IsFreeShipping = promotion.DiscountType == PromotionDiscountType.FreeShipping
            };

            options.Add(option);

            if (option.IsSelected)
            {
                appliedPromotion = promotion;
            }
        }

        return (options, appliedPromotion);
    }

    private async Task<int> GetCompletedOrdersCountAsync(Guid userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .CountAsync(o => o.UserId == userId && o.Status == OrderStatus.Completed && !o.IsDeleted);
    }

    private async Task MergeCartsAsync(Domain.Entities.Cart source, Domain.Entities.Cart destination)
    {
        await _context.Entry(source).Collection(c => c.Items).LoadAsync();
        await _context.Entry(destination).Collection(c => c.Items).LoadAsync();

        if (!source.Items.Any())
        {
            _context.Carts.Remove(source);
            await _context.SaveChangesAsync();
            return;
        }

        foreach (var item in source.Items.ToList())
        {
            var existing = destination.Items.FirstOrDefault(i => i.ProductId == item.ProductId);
            if (existing == null)
            {
                existing = new CartItem
                {
                    CartItemId = Guid.NewGuid(),
                    CartId = destination.CartId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.UnitPrice * item.Quantity,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = destination.UserId
                };

                await _context.CartItems.AddAsync(existing);
            }
            else
            {
                existing.Quantity += item.Quantity;
                existing.TotalPrice = existing.UnitPrice * existing.Quantity;
                existing.UpdatedAt = DateTimeOffset.UtcNow;
                existing.UpdatedBy = destination.UserId;
            }
        }

        _context.CartItems.RemoveRange(source.Items);
        _context.Carts.Remove(source);
        await _context.SaveChangesAsync();
    }

    private static string EnsureSessionCartKey(ISession session)
    {
        var existing = session.GetString(SessionCartKey);
        if (!string.IsNullOrWhiteSpace(existing))
        {
            return existing;
        }

        var newKey = Guid.NewGuid().ToString("N");
        session.SetString(SessionCartKey, newKey);
        return newKey;
    }

    private Guid? GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var user = httpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var identifier = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(identifier, out var result) ? result : null;
    }

    private static string BuildAvailabilityMessage(Product? product)
    {
        if (product == null)
        {
            return "Đang cập nhật tồn kho";
        }

        return product.AvailabilityStatus switch
        {
            Domain.Enums.ProductAvailabilityStatus.InStock when product.StockQty > 5
                => "Còn hàng tại kho",
            Domain.Enums.ProductAvailabilityStatus.InStock when product.StockQty > 0
                => "Sắp hết hàng",
            Domain.Enums.ProductAvailabilityStatus.OutOfStock
                => "Hết hàng - vui lòng quay lại sau",
            Domain.Enums.ProductAvailabilityStatus.ComingSoon
                => "Sắp về hàng",
            Domain.Enums.ProductAvailabilityStatus.Discontinued
                => "Ngừng kinh doanh",
            _ => "Đang cập nhật"
        };
    }

    private static CartSummaryViewModel CalculateSummary(decimal subtotal, int totalItems, Promotion? promotion)
    {
        var discount = 0m;
        var shipping = subtotal <= 0 ? 0m : DefaultShippingFee;
        var discountLabel = string.Empty;

        if (promotion != null)
        {
            switch (promotion.DiscountType)
            {
                case PromotionDiscountType.Percentage:
                    discount = CalculateDiscountAmount(promotion, subtotal);
                    discountLabel = $"Giảm {promotion.DiscountValue:#0}%";
                    break;
                case PromotionDiscountType.FixedAmount:
                    discount = Math.Min(promotion.DiscountValue, subtotal);
                    discountLabel = $"Giảm {promotion.DiscountValue:N0}₫";
                    break;
                case PromotionDiscountType.FreeShipping:
                    shipping = 0m;
                    discountLabel = "Miễn phí vận chuyển";
                    break;
            }
        }

        discount = Math.Clamp(discount, 0m, subtotal);

        return new CartSummaryViewModel
        {
            Subtotal = subtotal,
            DiscountAmount = discount,
            ShippingFee = shipping,
            ItemsCount = totalItems,
            AppliedPromotionId = promotion?.PromotionId,
            AppliedPromotionCode = promotion?.Code,
            AppliedPromotionName = promotion?.Name,
            DiscountLabel = discountLabel
        };
    }

    private static decimal CalculateDiscountAmount(Promotion promotion, decimal subtotal)
    {
        return promotion.DiscountType switch
        {
            PromotionDiscountType.Percentage => Math.Round(subtotal * promotion.DiscountValue / 100m, 0, MidpointRounding.AwayFromZero),
            PromotionDiscountType.FixedAmount => Math.Min(promotion.DiscountValue, subtotal),
            _ => 0m
        };
    }

    private string? GetSelectedPromotionCode()
    {
        return _httpContextAccessor.HttpContext?.Session?.GetString(SessionSelectedPromotionKey);
    }

    private void SetSelectedPromotionCode(string? code)
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        if (session == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            session.Remove(SessionSelectedPromotionKey);
        }
        else
        {
            session.SetString(SessionSelectedPromotionKey, code.Trim().ToUpperInvariant());
        }
    }

    private void ClearSelectedPromotionCode()
    {
        var session = _httpContextAccessor.HttpContext?.Session;
        session?.Remove(SessionSelectedPromotionKey);
    }
}

