using System;
using System.Collections.Generic;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class Brand : AuditableEntity
{
    public Guid BrandId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoPath { get; set; }
    public string? Website { get; set; }
    public bool IsVisible { get; set; } = true;
    public int DisplayOrder { get; set; }

    public ICollection<Product> Products { get; set; } = new HashSet<Product>();
}

