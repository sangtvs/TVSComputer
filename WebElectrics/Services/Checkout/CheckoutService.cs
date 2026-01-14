using System.Security.Claims;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Models.Cart;
using WebElectrics.Models.Checkout;
using WebElectrics.Services.Cart;
using WebElectrics.Services.Payments;

namespace WebElectrics.Services.Checkout;

public class CheckoutService : ICheckoutService
{
    private readonly ShopDbContext _context;
    private readonly ICartService _cartService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<CheckoutService> _logger;
    private readonly IVnPayService _vnPayService;

    public CheckoutService(
        ShopDbContext context,
        ICartService cartService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<CheckoutService> logger,
        IVnPayService vnPayService)
    {
        _context = context;
        _cartService = cartService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _vnPayService = vnPayService;
    }

    public async Task<CheckoutViewModel> GetCheckoutAsync()
    {
        var cart = await _cartService.GetCartAsync();
        if (!cart.Items.Any())
        {
            throw new InvalidOperationException("Giỏ hàng đang trống.");
        }

        var userId = GetCurrentUserId();
        var address = new CheckoutAddressViewModel
        {
            Email = GetCurrentUserEmail() ?? string.Empty,
            FullName = GetCurrentUserName() ?? string.Empty,
            PhoneNumber = ""
        };

        if (userId.HasValue)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId.Value);
            if (user != null)
            {
                address.FullName = string.IsNullOrWhiteSpace(address.FullName) ? user.FullName : address.FullName;
                address.Email = user.Email ?? address.Email;
                address.PhoneNumber = user.PhoneNumber ?? address.PhoneNumber;
                if (!string.IsNullOrWhiteSpace(user.DefaultShippingAddress))
                {
                    address.StreetAddress = user.DefaultShippingAddress;
                }
            }
        }

        var payment = new CheckoutPaymentViewModel
        {
            Method = PaymentMethod.Cod,
            AgreeTerms = cart.Items.Any()
        };

        var summary = await BuildSummaryAsync(cart, address, payment);

        return new CheckoutViewModel
        {
            Address = address,
            Payment = payment,
            Summary = summary,
            IsLoggedIn = userId.HasValue
        };
    }

    public async Task<CheckoutOrderSummaryViewModel> RefreshSummaryAsync(CheckoutAddressViewModel address, CheckoutPaymentViewModel payment)
    {
        var cart = await _cartService.GetCartAsync();
        return await BuildSummaryAsync(cart, address, payment);
    }

    public async Task<CheckoutCreateResult> CreateOrderAsync(CheckoutViewModel checkout)
    {
        if (!checkout.Payment.AgreeTerms)
        {
            throw new InvalidOperationException("Bạn cần đồng ý với điều khoản & điều kiện trước khi đặt hàng.");
        }

        var cart = await _cartService.GetCartAsync();
        if (!cart.Items.Any())
        {
            throw new InvalidOperationException("Không thể tạo đơn hàng với giỏ hàng trống.");
        }

        var userId = GetCurrentUserId();
        var orderId = Guid.NewGuid();
        var orderNumber = await GenerateOrderNumberAsync();

        var order = new Order
        {
            OrderId = orderId,
            UserId = userId ?? Guid.Empty,
            OrderNumber = orderNumber,
            Status = OrderStatus.Pending,
            PaymentMethod = checkout.Payment.Method,
            PaymentStatus = PaymentStatus.Pending,
            SubTotal = cart.Summary.Subtotal,
            ShippingFee = cart.Summary.ShippingFee,
            DiscountAmount = cart.Summary.DiscountAmount,
            TotalAmount = cart.Summary.GrandTotal,
            ShippingName = checkout.Address.FullName,
            ShippingPhone = checkout.Address.PhoneNumber,
            ShippingEmail = checkout.Address.Email,
            ShippingAddress = checkout.Address.StreetAddress,
            ShippingProvince = checkout.Address.Province,
            ShippingDistrict = checkout.Address.District,
            ShippingWard = checkout.Address.Ward,
            Note = checkout.Address.Note,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId
        };

        if (cart.Summary.AppliedPromotionId.HasValue)
        {
            order.AppliedPromotionId = cart.Summary.AppliedPromotionId;
            order.AppliedPromotionCode = cart.Summary.AppliedPromotionCode;
            order.AppliedPromotionName = cart.Summary.AppliedPromotionName;
        }

        var orderItems = cart.Items.Select(item => new OrderItem
        {
            OrderItemId = Guid.NewGuid(),
            OrderId = order.OrderId,
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            ProductSku = item.ProductId.ToString(),
            UnitPrice = item.UnitPrice,
            Quantity = item.Quantity,
            TotalPrice = item.TotalPrice,
            ProductThumbnail = item.ThumbnailUrl,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId
        }).ToList();

        await _context.Orders.AddAsync(order);
        await _context.OrderItems.AddRangeAsync(orderItems);

        await _context.SaveChangesAsync();

        if (cart.Summary.AppliedPromotionId.HasValue)
        {
            var promotion = await _context.Promotions
                .FirstOrDefaultAsync(p => p.PromotionId == cart.Summary.AppliedPromotionId.Value);

            if (promotion != null)
            {
                promotion.UsageCount += 1;
                promotion.UpdatedAt = DateTimeOffset.UtcNow;
            }

            if (userId.HasValue)
            {
                var redemption = await _context.PromotionRedemptions
                    .FirstOrDefaultAsync(pr =>
                        pr.PromotionId == cart.Summary.AppliedPromotionId.Value &&
                        pr.UserId == userId.Value);

                if (redemption == null)
                {
                    redemption = new PromotionRedemption
                    {
                        PromotionRedemptionId = Guid.NewGuid(),
                        PromotionId = cart.Summary.AppliedPromotionId.Value,
                        UserId = userId.Value,
                        UsageCount = 1,
                        CreatedAt = DateTimeOffset.UtcNow,
                        CreatedBy = userId.Value
                    };

                    await _context.PromotionRedemptions.AddAsync(redemption);
                }
                else
                {
                    redemption.UsageCount += 1;
                    redemption.UpdatedAt = DateTimeOffset.UtcNow;
                    redemption.UpdatedBy = userId.Value;
                }
            }

            await _context.SaveChangesAsync();
        }

        await _cartService.ClearCartAsync();

        string? paymentRedirectUrl = null;
        if (checkout.Payment.Method == PaymentMethod.VnPay)
        {
            var ipAddress = GetClientIp();
            paymentRedirectUrl = await _vnPayService.CreatePaymentUrlAsync(order.OrderId, ipAddress);
        }

        return new CheckoutCreateResult(orderNumber, paymentRedirectUrl);
    }

    private async Task<string> GenerateOrderNumberAsync()
    {
        var today = DateTime.UtcNow.ToString("yyyyMMdd");
        var latestOrder = await _context.Orders
            .Where(o => o.OrderNumber.StartsWith($"ORD{today}"))
            .OrderByDescending(o => o.OrderNumber)
            .Select(o => o.OrderNumber)
            .FirstOrDefaultAsync();

        var sequence = 1;
        if (!string.IsNullOrWhiteSpace(latestOrder) && latestOrder.Length >= 13)
        {
            var seqPart = latestOrder[^4..];
            if (int.TryParse(seqPart, out var currentSeq))
            {
                sequence = currentSeq + 1;
            }
        }

        return $"ORD{today}{sequence:0000}";
    }

    private Task<CheckoutOrderSummaryViewModel> BuildSummaryAsync(
        CartPageViewModel cart,
        CheckoutAddressViewModel address,
        CheckoutPaymentViewModel payment)
    {
        var items = cart.Items;
        var subtotal = cart.Summary.Subtotal;
        var discount = cart.Summary.DiscountAmount;
        var shipping = cart.Summary.ShippingFee;

        var paymentDisplay = payment.Method switch
        {
            PaymentMethod.Cod => new CheckoutOrderSummaryViewModel.PaymentMethodDisplay(
                "Thanh toán khi nhận hàng (COD)",
                "💵",
                "Thanh toán trực tiếp cho shipper, phí thu hộ 15.000₫"),
            PaymentMethod.VnPay => new CheckoutOrderSummaryViewModel.PaymentMethodDisplay(
                "Thanh toán VNPay",
                "💳",
                "Hỗ trợ thẻ ATM nội địa & quốc tế, miễn phí giao dịch"),
            _ => new CheckoutOrderSummaryViewModel.PaymentMethodDisplay("Phương thức khác", "💳", "Đang cập nhật")
        };

        var summary = new CheckoutOrderSummaryViewModel
        {
            Items = items,
            Subtotal = subtotal,
            DiscountAmount = discount,
            ShippingFee = shipping,
            ItemsCount = items.Sum(i => i.Quantity),
            PaymentMethod = paymentDisplay,
            ShippingAddressDisplay = BuildShippingDisplay(address),
            AppliedPromotionId = cart.Summary.AppliedPromotionId,
            AppliedPromotionCode = cart.Summary.AppliedPromotionCode,
            AppliedPromotionName = cart.Summary.AppliedPromotionName,
            DiscountLabel = cart.Summary.DiscountLabel
        };

        return Task.FromResult(summary);
    }

    private static string BuildShippingDisplay(CheckoutAddressViewModel address)
    {
        if (string.IsNullOrWhiteSpace(address.StreetAddress))
        {
            return "Chưa chọn địa chỉ giao hàng";
        }

        return $"{address.StreetAddress}, {address.Ward}, {address.District}, {address.Province}";
    }

    private Guid? GetCurrentUserId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var identifier = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(identifier, out var guid) ? guid : null;
    }

    private string? GetCurrentUserEmail()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
    }

    private string? GetCurrentUserName()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.Name;
    }

    private string GetClientIp()
    {
        return _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
    }
}

