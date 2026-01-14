using System;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Domain.Entities;

public class OrderStatusHistory : AuditableEntity
{
    public Guid OrderStatusHistoryId { get; set; }
    public Guid OrderId { get; set; }
    public OrderStatus FromStatus { get; set; }
    public OrderStatus ToStatus { get; set; }
    public Guid ChangedBy { get; set; }
    public string? Note { get; set; }

    public Order? Order { get; set; }
}

