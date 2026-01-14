namespace WebElectrics.Models.Cart;

public class CartPageViewModel
{
    public IReadOnlyCollection<CartItemViewModel> Items { get; init; } = Array.Empty<CartItemViewModel>();
    public CartSummaryViewModel Summary { get; init; } = new();
    public bool IsAuthenticated { get; init; }
    public string? AppliedCouponCode { get; init; }
    public string? Message { get; init; }
    public IReadOnlyCollection<CartCouponOptionViewModel> AvailableCoupons { get; init; } = Array.Empty<CartCouponOptionViewModel>();
    public bool RequiresLoginForCoupons { get; init; }
}

