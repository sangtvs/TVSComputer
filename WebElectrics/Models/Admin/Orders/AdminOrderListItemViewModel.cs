using System;
using System.Collections.Generic;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Models.Admin.Orders;

public class AdminOrderListItemViewModel
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusBadgeClass { get; set; } = string.Empty;
    public PaymentStatus PaymentStatus { get; set; }
    public string PaymentStatusLabel { get; set; } = string.Empty;
    public string PaymentStatusBadgeClass { get; set; } = string.Empty;
    public PaymentMethod PaymentMethod { get; set; }
    public string PaymentMethodLabel { get; set; } = string.Empty;
    public string? PromotionCode { get; set; }
    public IReadOnlyList<OrderProductSummary> Products { get; set; } = Array.Empty<OrderProductSummary>();
    public bool CanChangeStatus { get; set; }
    public IReadOnlyList<AdminOrderStatusOptionViewModel> StatusOptions { get; set; } = Array.Empty<AdminOrderStatusOptionViewModel>();
}

public class OrderProductSummary
{
    public OrderProductSummary(string name, string imageUrl, int quantity)
    {
        Name = name;
        ImageUrl = imageUrl;
        Quantity = quantity;
    }

    public string Name { get; }
    public string ImageUrl { get; }
    public int Quantity { get; }
}
