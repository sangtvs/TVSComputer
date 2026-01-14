using System;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Domain.Entities;

public class Payment : AuditableEntity
{
    public Guid PaymentId { get; set; }
    public Guid OrderId { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public decimal Amount { get; set; }
    public string TransactionCode { get; set; } = string.Empty;
    public string? ProviderResponse { get; set; }
    public DateTimeOffset? PaidAt { get; set; }

    public Order? Order { get; set; }
}

