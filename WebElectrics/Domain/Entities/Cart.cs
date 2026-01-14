using System;
using System.Collections.Generic;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class Cart : AuditableEntity
{
    public Guid CartId { get; set; }
    public Guid? UserId { get; set; }
    public string CartKey { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ApplicationUser? User { get; set; }
    public ICollection<CartItem> Items { get; set; } = new HashSet<CartItem>();
}

