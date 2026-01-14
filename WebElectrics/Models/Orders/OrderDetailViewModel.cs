using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Orders;

public class OrderDetailViewModel
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public string PaymentMethodLabel { get; set; } = string.Empty;
    public string PaymentStatusLabel { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string ShippingName { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public string ShippingEmail { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public IReadOnlyCollection<OrderItemDetail> Items { get; set; } = Array.Empty<OrderItemDetail>();
    public IReadOnlyCollection<OrderTimelineItemViewModel> Timeline { get; set; } = Array.Empty<OrderTimelineItemViewModel>();
    public bool CanCancel { get; set; }
    public bool CanRequestSupport { get; set; } = true;
    public bool CanDownloadInvoice { get; set; }
    public bool InvoiceSent { get; set; }
    public bool CanRetryPayment { get; set; }

    public record OrderItemDetail(string Name, string ThumbnailUrl, int Quantity, decimal UnitPrice, decimal TotalPrice);
}

