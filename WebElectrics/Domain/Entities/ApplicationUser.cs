using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace WebElectrics.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? AvatarUrl { get; set; }
    public string? DefaultShippingAddress { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
    public bool EmailConfirmedManually { get; set; }
    public int FailedLoginCount { get; set; }

    public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
    public ICollection<LoginHistory> LoginHistories { get; set; } = new HashSet<LoginHistory>();
    public ICollection<UserActivity> Activities { get; set; } = new HashSet<UserActivity>();
    public ICollection<PasswordHistory> PasswordHistories { get; set; } = new HashSet<PasswordHistory>();
    public ICollection<Cart> Carts { get; set; } = new HashSet<Cart>();
}

