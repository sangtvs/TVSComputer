using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Orders;

public class OrderListItemViewModel
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public IReadOnlyCollection<OrderProductSummary> Products { get; set; } = Array.Empty<OrderProductSummary>();

    public record OrderProductSummary(string Name, string ThumbnailUrl, int Quantity);
}

