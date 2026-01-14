using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class ProductSpecification : AuditableEntity
{
    public Guid ProductSpecificationId { get; set; }
    public Guid ProductId { get; set; }
    public string Label { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Product? Product { get; set; }
}

