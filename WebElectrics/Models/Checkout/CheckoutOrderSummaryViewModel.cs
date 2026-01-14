using WebElectrics.Models.Cart;

namespace WebElectrics.Models.Checkout;

public class CheckoutOrderSummaryViewModel : CartSummaryViewModel
{
    public IReadOnlyCollection<CartItemViewModel> Items { get; init; } = Array.Empty<CartItemViewModel>();
    public string ShippingAddressDisplay { get; init; } = string.Empty;
    public PaymentMethodDisplay PaymentMethod { get; init; } = new();

    public record PaymentMethodDisplay(string Label = "", string Icon = "", string Description = "");
}

