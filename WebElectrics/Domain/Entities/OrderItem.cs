using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class OrderItem : AuditableEntity
{
    public Guid OrderItemId { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSku { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public string? ProductThumbnail { get; set; }

    public Order? Order { get; set; }
    public Product? Product { get; set; }
}

