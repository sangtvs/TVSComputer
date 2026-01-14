namespace WebElectrics.Models.Checkout;

public record CheckoutCreateResult(string OrderNumber, string? PaymentRedirectUrl = null);

