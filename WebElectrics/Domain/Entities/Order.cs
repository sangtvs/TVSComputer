using System;
using System.Collections.Generic;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Domain.Entities;

public class Order : AuditableEntity
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public decimal SubTotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public Guid? AppliedPromotionId { get; set; }
    public string? AppliedPromotionCode { get; set; }
    public string? AppliedPromotionName { get; set; }
    public string ShippingName { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public string ShippingEmail { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? ShippingProvince { get; set; }
    public string? ShippingDistrict { get; set; }
    public string? ShippingWard { get; set; }
    public string? Note { get; set; }
    public bool IsInvoiceSent { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>();
    public ICollection<OrderStatusHistory> StatusHistories { get; set; } = new HashSet<OrderStatusHistory>();
    public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
}

