using System;
using System.Collections.Generic;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class Category : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Icon { get; set; }
    public string? ImagePath { get; set; }
    public bool IsVisible { get; set; } = true;
    public Guid? ParentId { get; set; }
    public int DisplayOrder { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    public Category? Parent { get; set; }
    public ICollection<Category> Children { get; set; } = new HashSet<Category>();
    public ICollection<Product> Products { get; set; } = new HashSet<Product>();
}

