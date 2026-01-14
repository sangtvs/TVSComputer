namespace WebElectrics.Models.Cart;

public class CartSummaryViewModel
{
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal GrandTotal => Subtotal - DiscountAmount + ShippingFee;
    public int ItemsCount { get; set; }
    public Guid? AppliedPromotionId { get; set; }
    public string? AppliedPromotionCode { get; set; }
    public string? AppliedPromotionName { get; set; }
    public string? DiscountLabel { get; set; }
}

