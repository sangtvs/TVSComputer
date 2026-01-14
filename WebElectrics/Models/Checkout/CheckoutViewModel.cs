using WebElectrics.Models.Cart;

namespace WebElectrics.Models.Checkout;

public class CheckoutViewModel
{
    public CheckoutAddressViewModel Address { get; set; } = new();
    public CheckoutPaymentViewModel Payment { get; set; } = new();
    public CheckoutOrderSummaryViewModel Summary { get; set; } = new();
    public IReadOnlyCollection<CartItemViewModel> Items => Summary.Items;
    public bool IsLoggedIn { get; set; }
    public bool RequiresLogin => !IsLoggedIn;
    public string? ErrorMessage { get; set; }
}

