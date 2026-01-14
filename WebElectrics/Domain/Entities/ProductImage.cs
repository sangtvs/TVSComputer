using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class ProductImage : AuditableEntity
{
    public Guid ProductImageId { get; set; }
    public Guid ProductId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public string? AltText { get; set; }

    public Product? Product { get; set; }
}

