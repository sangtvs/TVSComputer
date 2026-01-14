using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class CartItem : AuditableEntity
{
    public Guid CartItemId { get; set; }
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public Cart? Cart { get; set; }
    public Product? Product { get; set; }
}

