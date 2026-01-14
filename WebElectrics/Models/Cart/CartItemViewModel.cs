namespace WebElectrics.Models.Cart;

public class CartItemViewModel
{
    public Guid CartItemId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSlug { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = "/uploads/products/placeholder.svg";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;
    public int StockQuantity { get; set; }
    public string AvailabilityMessage { get; set; } = string.Empty;
}

