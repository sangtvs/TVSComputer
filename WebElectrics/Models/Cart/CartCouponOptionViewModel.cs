namespace WebElectrics.Models.Cart;

public class CartCouponOptionViewModel
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string BenefitText { get; init; } = string.Empty;
    public string SavingsPreview { get; init; } = string.Empty;
    public decimal? MinimumOrderAmount { get; init; }
    public bool IsSelected { get; init; }
    public bool IsDisabled { get; init; }
    public string? DisabledReason { get; init; }
    public bool IsFreeShipping { get; init; }
}

