using System;
using System.Collections.Generic;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class Review : AuditableEntity
{
    public Guid ReviewId { get; set; }
    public Guid ProductId { get; set; }
    public Guid UserId { get; set; }
    public Guid OrderId { get; set; }
    public decimal Rating { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsFlagged { get; set; }
    public string? FlagReason { get; set; }
    public string? ImagesJson { get; set; }
    public int HelpfulCount { get; set; }

    public Product? Product { get; set; }
    public ApplicationUser? User { get; set; }
    public Order? Order { get; set; }
    public ICollection<ReviewImage> ReviewImages { get; set; } = new HashSet<ReviewImage>();
}

