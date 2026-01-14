using System.ComponentModel.DataAnnotations;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Checkout;

public class CheckoutPaymentViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
    public PaymentMethod Method { get; set; }

    public bool AgreeTerms { get; set; }
    public string? CouponCode { get; set; }
}

