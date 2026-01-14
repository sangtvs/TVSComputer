using System;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Domain.Entities;

public class OrderSupportTicket : AuditableEntity
{
    public Guid OrderSupportTicketId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? UserId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderTicketType TicketType { get; set; }
    public TicketPriority Priority { get; set; } = TicketPriority.Normal;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public string? Response { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    public Order? Order { get; set; }
    public ApplicationUser? User { get; set; }
}

