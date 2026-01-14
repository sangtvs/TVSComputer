using System;
using System.Collections.Generic;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Orders;

public class AdminOrderDetailViewModel
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusLabel { get; set; } = string.Empty;
    public string PaymentStatusBadgeClass { get; set; } = string.Empty;
    public PaymentMethod PaymentMethod { get; set; }
    public string PaymentMethodLabel { get; set; } = string.Empty;
    public bool IsInvoiceSent { get; set; }
    public bool CanDownloadInvoice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? AppliedPromotionCode { get; set; }
    public string? AppliedPromotionName { get; set; }
    public string ShippingName { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public string ShippingEmail { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }
    public IReadOnlyList<AdminOrderItemDetailViewModel> Items { get; set; } = Array.Empty<AdminOrderItemDetailViewModel>();
    public IReadOnlyList<AdminOrderTimelineItemViewModel> Timeline { get; set; } = Array.Empty<AdminOrderTimelineItemViewModel>();
    public IReadOnlyList<AdminOrderStatusHistoryViewModel> StatusHistories { get; set; } = Array.Empty<AdminOrderStatusHistoryViewModel>();
    public IReadOnlyList<AdminOrderPaymentLogViewModel> Payments { get; set; } = Array.Empty<AdminOrderPaymentLogViewModel>();
    public IReadOnlyList<AdminOrderSupportTicketViewModel> SupportTickets { get; set; } = Array.Empty<AdminOrderSupportTicketViewModel>();
    public bool CanChangeStatus { get; set; }
    public IReadOnlyList<AdminOrderStatusOptionViewModel> StatusOptions { get; set; } = Array.Empty<AdminOrderStatusOptionViewModel>();
}

public class AdminOrderItemDetailViewModel
{
    public string ProductName { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string? ProductSku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public class AdminOrderTimelineItemViewModel
{
    public OrderStatus Status { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset? Timestamp { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsCurrent { get; set; }
}

public class AdminOrderStatusHistoryViewModel
{
    public OrderStatus FromStatus { get; set; }
    public string FromStatusLabel { get; set; } = string.Empty;
    public OrderStatus ToStatus { get; set; }
    public string ToStatusLabel { get; set; } = string.Empty;
    public string ChangedBy { get; set; } = string.Empty;
    public DateTimeOffset ChangedAt { get; set; }
    public string? Note { get; set; }
}

public class AdminOrderPaymentLogViewModel
{
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string TransactionCode { get; set; } = string.Empty;
    public DateTimeOffset? PaidAt { get; set; }
    public string? ProviderResponse { get; set; }
}

public class AdminOrderSupportTicketViewModel
{
    public Guid TicketId { get; set; }
    public string TicketType { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public string? Description { get; set; }
    public string? Response { get; set; }
}
