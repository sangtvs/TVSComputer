using WebElectrics.Models.Checkout;

namespace WebElectrics.Services.Checkout;

public interface ICheckoutService
{
    Task<CheckoutViewModel> GetCheckoutAsync();
    Task<CheckoutOrderSummaryViewModel> RefreshSummaryAsync(CheckoutAddressViewModel address, CheckoutPaymentViewModel payment);
    Task<CheckoutCreateResult> CreateOrderAsync(CheckoutViewModel checkout);
}

