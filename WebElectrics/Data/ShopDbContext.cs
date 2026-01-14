using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Domain.Common;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;

namespace WebElectrics.Data;

public class ShopDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductSpecification> ProductSpecifications => Set<ProductSpecification>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewImage> ReviewImages => Set<ReviewImage>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<PasswordHistory> PasswordHistories => Set<PasswordHistory>();
    public DbSet<LoginHistory> LoginHistories => Set<LoginHistory>();
    public DbSet<UserActivity> UserActivities => Set<UserActivity>();
    public DbSet<OrderSupportTicket> OrderSupportTickets => Set<OrderSupportTicket>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromotionRedemption> PromotionRedemptions => Set<PromotionRedemption>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureIdentityTables(builder);
        ConfigureRelationships(builder);
        ApplySoftDeleteFilters(builder);
        SeedInitialData(builder);
    }

    private static void ConfigureIdentityTables(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.FullName).HasMaxLength(150);
            entity.Property(u => u.Address).HasMaxLength(500);
            entity.Property(u => u.AvatarUrl).HasMaxLength(500);
            entity.Property(u => u.DefaultShippingAddress).HasMaxLength(500);
        });

        builder.Entity<ApplicationRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
    }

    private static void ConfigureRelationships(ModelBuilder builder)
    {
        builder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);
            entity.HasIndex(c => c.Slug).IsUnique();
            entity.Property(c => c.Name).HasMaxLength(150);
            entity.Property(c => c.Slug).HasMaxLength(180);
            entity.Property(c => c.Icon).HasMaxLength(100);
            entity.Property(c => c.ImagePath).HasMaxLength(300);
            entity.HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Brand>(entity =>
        {
            entity.HasKey(b => b.BrandId);
            entity.HasIndex(b => b.Slug).IsUnique();
            entity.Property(b => b.Name).HasMaxLength(150);
            entity.Property(b => b.Slug).HasMaxLength(180);
            entity.Property(b => b.LogoPath).HasMaxLength(300);
            entity.Property(b => b.Website).HasMaxLength(255);
        });

        builder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);
            entity.HasIndex(p => p.Slug).IsUnique();
            entity.HasIndex(p => p.Sku).IsUnique();
            entity.Property(p => p.Name).HasMaxLength(255);
            entity.Property(p => p.Slug).HasMaxLength(300);
            entity.Property(p => p.Sku).HasMaxLength(100);
            entity.Property(p => p.PriceOriginal).HasPrecision(18, 2);
            entity.Property(p => p.PriceSell).HasPrecision(18, 2);
            entity.Property(p => p.DiscountPercent).HasPrecision(5, 2);
            entity.Property(p => p.ShippingWeight).HasPrecision(8, 2);
            entity.Property(p => p.ShortDescription).HasMaxLength(500);
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);
            entity.HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId);
        });

        builder.Entity<ProductImage>(entity =>
        {
            entity.HasKey(pi => pi.ProductImageId);
            entity.Property(pi => pi.ImagePath).HasMaxLength(300);
            entity.HasOne(pi => pi.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.ProductId);
        });

        builder.Entity<ProductSpecification>(entity =>
        {
            entity.HasKey(ps => ps.ProductSpecificationId);
            entity.Property(ps => ps.Label).HasMaxLength(150);
            entity.HasOne(ps => ps.Product)
                .WithMany(p => p.Specifications)
                .HasForeignKey(ps => ps.ProductId);
        });

        builder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.CartId);
            entity.HasIndex(c => c.CartKey).IsUnique();
            entity.Property(c => c.CartKey).HasMaxLength(120);
            entity.HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.CartItemId);
            entity.HasIndex(ci => new { ci.CartId, ci.ProductId }).IsUnique();
            entity.Property(ci => ci.UnitPrice).HasPrecision(18, 2);
            entity.Property(ci => ci.TotalPrice).HasPrecision(18, 2);
            entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId);
            entity.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId);
        });

        builder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.HasIndex(o => o.AppliedPromotionId);
            entity.Property(o => o.OrderNumber).HasMaxLength(30);
            entity.Property(o => o.SubTotal).HasPrecision(18, 2);
            entity.Property(o => o.ShippingFee).HasPrecision(18, 2);
            entity.Property(o => o.DiscountAmount).HasPrecision(18, 2);
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
            entity.Property(o => o.ShippingName).HasMaxLength(150);
            entity.Property(o => o.ShippingPhone).HasMaxLength(20);
            entity.Property(o => o.ShippingEmail).HasMaxLength(150);
            entity.Property(o => o.ShippingAddress).HasMaxLength(500);
            entity.Property(o => o.AppliedPromotionCode).HasMaxLength(30);
            entity.Property(o => o.AppliedPromotionName).HasMaxLength(150);
            entity.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);
        });

        builder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.OrderItemId);
            entity.Property(oi => oi.ProductName).HasMaxLength(255);
            entity.Property(oi => oi.ProductSku).HasMaxLength(100);
            entity.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            entity.Property(oi => oi.TotalPrice).HasPrecision(18, 2);
            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId);
            entity.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId);
        });

        builder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);
            entity.Property(p => p.TransactionCode).HasMaxLength(100);
            entity.Property(p => p.Amount).HasPrecision(18, 2);
            entity.HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId);
        });

        builder.Entity<OrderStatusHistory>(entity =>
        {
            entity.HasKey(osh => osh.OrderStatusHistoryId);
            entity.HasOne(osh => osh.Order)
                .WithMany(o => o.StatusHistories)
                .HasForeignKey(osh => osh.OrderId);
        });

        builder.Entity<Review>(entity =>
        {
            entity.HasKey(r => r.ReviewId);
            entity.Property(r => r.Rating)
                .HasPrecision(2, 1);
            entity.Property(r => r.Title).HasMaxLength(255);
            entity.Property(r => r.FlagReason).HasMaxLength(500);
            entity.Property(r => r.ImagesJson).HasColumnName("Images").HasColumnType("nvarchar(max)");
            entity.HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Order)
                .WithMany()
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ReviewImage>(entity =>
        {
            entity.HasKey(ri => ri.ReviewImageId);
            entity.Property(ri => ri.ImagePath).HasMaxLength(300);
            entity.HasOne(ri => ri.Review)
                .WithMany(r => r.ReviewImages)
                .HasForeignKey(ri => ri.ReviewId);
        });

        builder.Entity<PasswordResetToken>(entity =>
        {
            entity.HasKey(pr => pr.PasswordResetTokenId);
            entity.HasIndex(pr => pr.Token).IsUnique();
            entity.Property(pr => pr.Token).HasMaxLength(512);
            entity.HasOne(pr => pr.User)
                .WithMany()
                .HasForeignKey(pr => pr.UserId);
        });

        builder.Entity<PasswordHistory>(entity =>
        {
            entity.HasKey(ph => ph.PasswordHistoryId);
            entity.Property(ph => ph.PasswordHash).HasMaxLength(500);
            entity.HasOne(ph => ph.User)
                .WithMany(u => u.PasswordHistories)
                .HasForeignKey(ph => ph.UserId);
        });

        builder.Entity<LoginHistory>(entity =>
        {
            entity.HasKey(lh => lh.LoginHistoryId);
            entity.Property(lh => lh.IpAddress).HasMaxLength(50);
            entity.Property(lh => lh.DeviceInfo).HasMaxLength(255);
            entity.HasOne(lh => lh.User)
                .WithMany(u => u.LoginHistories)
                .HasForeignKey(lh => lh.UserId);
        });

        builder.Entity<UserActivity>(entity =>
        {
            entity.HasKey(ua => ua.UserActivityId);
            entity.Property(ua => ua.Action).HasMaxLength(100);
            entity.Property(ua => ua.IpAddress).HasMaxLength(50);
            entity.Property(ua => ua.UserAgent).HasMaxLength(255);
            entity.HasOne(ua => ua.User)
                .WithMany(u => u.Activities)
                .HasForeignKey(ua => ua.UserId);
        });

        builder.Entity<OrderSupportTicket>(entity =>
        {
            entity.HasKey(t => t.OrderSupportTicketId);
            entity.HasIndex(t => t.OrderNumber);
            entity.Property(t => t.OrderNumber).HasMaxLength(30);
            entity.Property(t => t.Subject).HasMaxLength(200);
            entity.Property(t => t.Status).HasMaxLength(50);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.Property(t => t.Priority)
                .HasConversion<int>();
            entity.HasOne(t => t.Order)
                .WithMany()
                .HasForeignKey(t => t.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Promotion>(entity =>
        {
            entity.HasKey(p => p.PromotionId);
            entity.HasIndex(p => p.Code).IsUnique();
            entity.Property(p => p.Code).HasMaxLength(30);
            entity.Property(p => p.Name).HasMaxLength(150);
            entity.Property(p => p.Description).HasMaxLength(500);
            entity.Property(p => p.Conditions).HasMaxLength(1000);
            entity.Property(p => p.DiscountValue).HasColumnType("decimal(18,2)");
            entity.Property(p => p.MinimumOrderAmount).HasColumnType("decimal(18,2)");
            entity.Property(p => p.IsForFirstPurchase).HasDefaultValue(false);
            entity.Property(p => p.RequiredCompletedOrders).HasDefaultValue(null);
        });

        builder.Entity<PromotionRedemption>(entity =>
        {
            entity.HasKey(pr => pr.PromotionRedemptionId);
            entity.HasIndex(pr => new { pr.PromotionId, pr.UserId }).IsUnique();
            entity.Property(pr => pr.UsageCount).HasDefaultValue(0);
            entity.HasOne(pr => pr.Promotion)
                .WithMany()
                .HasForeignKey(pr => pr.PromotionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(pr => pr.User)
                .WithMany()
                .HasForeignKey(pr => pr.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ApplySoftDeleteFilters(ModelBuilder builder)
    {
        var softDeleteEntityTypes = builder.Model
            .GetEntityTypes()
            .Where(e => typeof(SoftDeleteEntity).IsAssignableFrom(e.ClrType));

        foreach (var entityType in softDeleteEntityTypes)
        {
            var method = typeof(ShopDbContext)
                .GetMethod(nameof(CreateSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                ?.MakeGenericMethod(entityType.ClrType);

            if (method?.Invoke(null, Array.Empty<object>()) is LambdaExpression filter)
            {
                builder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }
    }

    private static LambdaExpression CreateSoftDeleteFilter<TEntity>() where TEntity : SoftDeleteEntity
    {
        Expression<Func<TEntity, bool>> filter = entity => !entity.IsDeleted;
        return filter;
    }

    private static void SeedInitialData(ModelBuilder builder)
    {
        var seedTimestamp = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var systemUserId = Guid.Parse("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7");
        var adminRoleId = Guid.Parse("3c9c8d90-5a8a-4b9a-9d86-f74cf42f3d02");
        var customerRoleId = Guid.Parse("c54b56c2-5a50-4c76-aec7-5f9daf7afdf5");

        var adminRole = new ApplicationRole
        {
            Id = adminRoleId,
            Name = "Admin",
            NormalizedName = "ADMIN",
            Description = "Quản trị viên hệ thống",
            CreatedAt = seedTimestamp
        };

        var customerRole = new ApplicationRole
        {
            Id = customerRoleId,
            Name = "Customer",
            NormalizedName = "CUSTOMER",
            Description = "Khách hàng",
            CreatedAt = seedTimestamp
        };

        var adminUser = new ApplicationUser
        {
            Id = systemUserId,
            UserName = "adtvscomputer@gmail.com",
            NormalizedUserName = "ADTVSCOMPUTER@GMAIL.COM",
            Email = "adtvscomputer@gmail.com",
            NormalizedEmail = "ADTVSCOMPUTER@GMAIL.COM",
            EmailConfirmed = true,
            FullName = "TVS Computer Admin",
            PhoneNumber = "0900000000",
            Address = "Yên Nghĩa, Hà Đông, Hà Nội",
            IsActive = true,
            CreatedAt = seedTimestamp
        };

        adminUser.PasswordHash = "AQAAAAIAAYagAAAAEHJgFUFCGYkx6LnIG/OSUHI9+jkU/95YhNz3m8bx9ZIdu6qpmmeg1YDXylAEuLFdeA==";
        adminUser.SecurityStamp = "333aa50f-f08e-46b0-820a-96aaaf89d768";
        adminUser.ConcurrencyStamp = "d2194ade-4a9a-437c-a66e-108b0c23e80a";

        builder.Entity<ApplicationRole>().HasData(adminRole, customerRole);
        builder.Entity<ApplicationUser>().HasData(adminUser);
        builder.Entity<IdentityUserRole<Guid>>().HasData(
            new IdentityUserRole<Guid>
            {
                RoleId = adminRoleId,
                UserId = systemUserId
            });

        SeedCatalogData(builder, systemUserId, seedTimestamp);
    }

    private static void SeedCatalogData(ModelBuilder builder, Guid systemUserId, DateTimeOffset createdAt)
    {
        var categories = new[]
        {
            new Category
            {
                CategoryId = Guid.Parse("f2be4427-7bda-4ab5-9f40-3d74a53ce38d"),
                Name = "Laptop Ultrabook",
                Slug = "laptop-ultrabook",
                ImagePath = "/uploads/categories/laptop-ultrabook.jpg",
                DisplayOrder = 1,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("6b3ee137-9a8f-4d75-a853-3b091696e4d4"),
                Name = "Laptop Gaming",
                Slug = "laptop-gaming",
                ImagePath = "/uploads/categories/laptop-gaming.jpg",
                DisplayOrder = 2,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("a2d25d89-6af3-4c81-9960-b99ef54cfa43"),
                Name = "PC Workstation",
                Slug = "pc-workstation",
                ImagePath = "/uploads/categories/pc-workstation.jpg",
                DisplayOrder = 3,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("3e94528d-5f76-4b58-ae9b-56a0f6cecc1a"),
                Name = "PC Gaming",
                Slug = "pc-gaming",
                ImagePath = "/uploads/categories/pc-gaming.jpg",
                DisplayOrder = 4,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("c4e9ad7b-abe3-46a5-8a8d-28de0f4d9c83"),
                Name = "CPU",
                Slug = "cpu",
                ImagePath = "/uploads/categories/cpu.jpg",
                DisplayOrder = 5,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("1c16bb21-9306-494c-9a38-4484a1c2cc74"),
                Name = "GPU",
                Slug = "gpu",
                ImagePath = "/uploads/categories/gpu.jpg",
                DisplayOrder = 6,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("9c96f2fc-cd5a-4edd-8f4e-0ce460a90d1f"),
                Name = "RAM",
                Slug = "ram",
                ImagePath = "/uploads/categories/ram.jpg",
                DisplayOrder = 7,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("0f9897e8-7b68-4cf3-8e4f-4f6881f2bc11"),
                Name = "SSD",
                Slug = "ssd",
                ImagePath = "/uploads/categories/ssd.jpg",
                DisplayOrder = 8,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("a17af5a1-5d9a-4d28-b66f-96455ce49963"),
                Name = "Màn hình",
                Slug = "monitor",
                ImagePath = "/uploads/categories/monitor.jpg",
                DisplayOrder = 9,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Category
            {
                CategoryId = Guid.Parse("a8893b0d-44f0-40a3-9c87-285bc2ae2adb"),
                Name = "Phụ kiện",
                Slug = "peripheral",
                ImagePath = "/uploads/categories/peripheral.jpg",
                DisplayOrder = 10,
                IsVisible = true,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }
        };
        builder.Entity<Category>().HasData(categories);

        var brands = new[]
        {
            new Brand
            {
                BrandId = Guid.Parse("6d6ee87b-2a76-4e4a-8f4f-6d0b8b5bd4a1"),
                Name = "Dell",
                Slug = "dell",
                LogoPath = "/uploads/brands/dell.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("9a2f5d42-7f32-42fb-9d34-1b098fae3ee5"),
                Name = "Asus",
                Slug = "asus",
                LogoPath = "/uploads/brands/asus.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("46d9a0d0-9d7f-4fda-96d7-21f0ad2bff1a"),
                Name = "HP",
                Slug = "hp",
                LogoPath = "/uploads/brands/hp.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("c79d08ad-4a6e-4a6a-9c68-537454b6ca96"),
                Name = "Lenovo",
                Slug = "lenovo",
                LogoPath = "/uploads/brands/lenovo.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("1c2cf6d0-687d-4f1a-9f55-64fdf0d6c2f9"),
                Name = "MSI",
                Slug = "msi",
                LogoPath = "/uploads/brands/msi.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("a5f1d1b8-8448-4c66-8432-f7f1c1d7f91d"),
                Name = "Acer",
                Slug = "acer",
                LogoPath = "/uploads/brands/acer.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("f2f76345-61bb-4f10-9a2f-18f0b449dd57"),
                Name = "Gigabyte",
                Slug = "gigabyte",
                LogoPath = "/uploads/brands/gigabyte.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("0d0abdea-0d2e-4e17-8c9f-1c2df8a75fcb"),
                Name = "Intel",
                Slug = "intel",
                LogoPath = "/uploads/brands/intel.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("b2f18445-0a15-45ad-a41c-8d4782551d2e"),
                Name = "AMD",
                Slug = "amd",
                LogoPath = "/uploads/brands/amd.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("fe0c7d84-7ae6-4f0f-81c5-db01a5e12ce0"),
                Name = "NVIDIA",
                Slug = "nvidia",
                LogoPath = "/uploads/brands/nvidia.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("c1f6418f-6cc6-4d62-b571-1a632d0105d7"),
                Name = "Samsung",
                Slug = "samsung",
                LogoPath = "/uploads/brands/samsung.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("aab93a9e-6d7a-44b2-9ffb-4a1fb26a40cc"),
                Name = "Western Digital",
                Slug = "western-digital",
                LogoPath = "/uploads/brands/western-digital.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("6b859504-517a-4e58-8d7b-cac8c7a90bf1"),
                Name = "LG",
                Slug = "lg",
                LogoPath = "/uploads/brands/lg.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("b9e7af03-3a0e-45d4-8051-d63dff5f8e0d"),
                Name = "Corsair",
                Slug = "corsair",
                LogoPath = "/uploads/brands/corsair.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Brand
            {
                BrandId = Guid.Parse("5b78466c-f989-4f63-b8f4-2b4e5e4f9d11"),
                Name = "Logitech",
                Slug = "logitech",
                LogoPath = "/uploads/brands/logitech.png",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }
        };
        builder.Entity<Brand>().HasData(brands);

        var categoryLookup = categories.ToDictionary(c => c.Slug, c => c.CategoryId);
        var brandLookup = brands.ToDictionary(b => b.Slug, b => b.BrandId);

        var products = new[]
        {
            new Product
            {
                ProductId = Guid.Parse("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"),
                Name = "Dell XPS 13 9315",
                Slug = "dell-xps-13-9315",
                Sku = "DL-XPS-9315",
                PriceOriginal = 32990000m,
                PriceSell = 28990000m,
                DiscountPercent = 12.1m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 15,
                LowStockThreshold = 5,
                ShortDescription = "Ultrabook 13 inch siêu nhẹ với màn hình InfinityEdge và thời lượng pin vượt trội.",
                Description = "Dell XPS 13 9315 trang bị Intel Core i7-1360P, 16GB RAM LPDDR5 và SSD 512GB, phù hợp cho công việc di động cao cấp.",
                CategoryId = categoryLookup["laptop-ultrabook"],
                BrandId = brandLookup["dell"],
                SeoMetaTitle = "Dell XPS 13 9315 chính hãng",
                SeoMetaDescription = "Dell XPS 13 9315 viền mỏng, hiệu năng mạnh mẽ, bảo hành chính hãng tại TVS Computer.",
                SeoKeywords = "Dell,XPS 13,Ultrabook",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 1.2m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"),
                Name = "HP Spectre x360 14",
                Slug = "hp-spectre-x360-14",
                Sku = "HP-SPX360-14",
                PriceOriginal = 34990000m,
                PriceSell = 30990000m,
                DiscountPercent = 11.4m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 20,
                LowStockThreshold = 5,
                ShortDescription = "Laptop xoay gập 2-trong-1 với màn hình OLED 13.5\" sắc nét.",
                Description = "HP Spectre x360 14 sở hữu CPU Intel Core i7-1355U, RAM 16GB, SSD 1TB và bút HP Rechargeable MPP 2.0, đáp ứng mọi nhu cầu sáng tạo.",
                CategoryId = categoryLookup["laptop-ultrabook"],
                BrandId = brandLookup["hp"],
                SeoMetaTitle = "HP Spectre x360 14 OLED",
                SeoMetaDescription = "Laptop 2-in-1 HP Spectre x360 14 chính hãng, màn hình OLED tuyệt đẹp, hiệu năng mạnh mẽ.",
                SeoKeywords = "HP,Spectre x360,OLED",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 1.3m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("d229df2c-637e-4af7-8f8b-864add863e61"),
                Name = "Lenovo ThinkPad X1 Carbon Gen 11",
                Slug = "lenovo-thinkpad-x1-carbon-gen11",
                Sku = "LN-X1C-G11",
                PriceOriginal = 38990000m,
                PriceSell = 33990000m,
                DiscountPercent = 12.8m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 18,
                LowStockThreshold = 5,
                ShortDescription = "ThinkPad X1 Carbon Gen 11 - chuẩn doanh nhân với độ bền MIL-STD.",
                Description = "Lenovo ThinkPad X1 Carbon Gen 11 trang bị Intel Core i7-1370P, RAM 32GB, SSD 1TB, màn 2.8K, bàn phím ThinkPad trứ danh.",
                CategoryId = categoryLookup["laptop-ultrabook"],
                BrandId = brandLookup["lenovo"],
                SeoMetaTitle = "ThinkPad X1 Carbon Gen 11 cao cấp",
                SeoMetaDescription = "Laptop doanh nhân Lenovo ThinkPad X1 Carbon Gen 11 bền bỉ, hiệu năng mạnh tại TVS Computer.",
                SeoKeywords = "Lenovo,ThinkPad,X1 Carbon",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 1.1m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"),
                Name = "ASUS ZenBook 14 OLED (UX3402)",
                Slug = "asus-zenbook-14-oled-ux3402",
                Sku = "AS-ZB14-OLED",
                PriceOriginal = 29990000m,
                PriceSell = 25990000m,
                DiscountPercent = 13.3m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 25,
                LowStockThreshold = 8,
                ShortDescription = "ZenBook 14 OLED viền siêu mỏng, màn 2.8K 90Hz tuyệt đẹp.",
                Description = "ASUS ZenBook 14 OLED UX3402 với Intel Core i7-1360P, RAM 16GB, SSD 512GB và ASUS NumberPad 2.0 tiện lợi.",
                CategoryId = categoryLookup["laptop-ultrabook"],
                BrandId = brandLookup["asus"],
                SeoMetaTitle = "ASUS ZenBook 14 OLED 2024",
                SeoMetaDescription = "Trải nghiệm màn hình OLED tuyệt đẹp cùng ZenBook 14 tại TVS Computer.",
                SeoKeywords = "ASUS,ZenBook,OLED",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 1.35m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"),
                Name = "ASUS ROG Strix G16 (2024)",
                Slug = "asus-rog-strix-g16-2024",
                Sku = "AS-ROG-G16-2024",
                PriceOriginal = 44990000m,
                PriceSell = 39990000m,
                DiscountPercent = 11.1m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 12,
                LowStockThreshold = 4,
                ShortDescription = "Laptop gaming ROG Strix G16 - RTX 4070, màn 240Hz, tản nhiệt buồng hơi.",
                Description = "ROG Strix G16 trang bị Intel Core i9-14900HX, RTX 4070 8GB, RAM 32GB, SSD 1TB, hệ thống tản nhiệt Tri-Fan mát mẻ.",
                CategoryId = categoryLookup["laptop-gaming"],
                BrandId = brandLookup["asus"],
                SeoMetaTitle = "ROG Strix G16 RTX 4070 chính hãng",
                SeoMetaDescription = "Laptop gaming ASUS ROG Strix G16 2024 với RTX 4070, màn 240Hz, mua tại TVS Computer.",
                SeoKeywords = "ASUS,ROG Strix,G16,RTX 4070",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 2.3m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("7d65f277-8ee0-4565-929e-b3560e1ec8c8"),
                Name = "MSI Raider GE78 HX",
                Slug = "msi-raider-ge78-hx",
                Sku = "MS-GE78-HX",
                PriceOriginal = 56990000m,
                PriceSell = 52990000m,
                DiscountPercent = 7.0m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 8,
                LowStockThreshold = 3,
                ShortDescription = "MSI Raider GE78 HX với dải RGB Mystic Light, hiệu năng đỉnh cao.",
                Description = "Raider GE78 HX sở hữu Intel Core i9-14900HX, RTX 4080 12GB, RAM 32GB và màn IPS 17\" 240Hz.",
                CategoryId = categoryLookup["laptop-gaming"],
                BrandId = brandLookup["msi"],
                SeoMetaTitle = "MSI Raider GE78 HX RTX 4080",
                SeoMetaDescription = "Laptop gaming MSI Raider GE78 HX cao cấp, mua tại TVS Computer.",
                SeoKeywords = "MSI,Raider,GE78,RTX 4080",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 2.9m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"),
                Name = "Acer Predator Helios 16",
                Slug = "acer-predator-helios-16",
                Sku = "AC-HEL16-4080",
                PriceOriginal = 42990000m,
                PriceSell = 37990000m,
                DiscountPercent = 11.6m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 14,
                LowStockThreshold = 4,
                ShortDescription = "Predator Helios 16 - RTX 4080, màn Mini LED 250Hz cực sắc.",
                Description = "Acer Predator Helios 16 có Intel Core i9-13900HX, RTX 4080, RAM 32GB, SSD 1TB và hệ thống tản FrostBlade.",
                CategoryId = categoryLookup["laptop-gaming"],
                BrandId = brandLookup["acer"],
                SeoMetaTitle = "Acer Predator Helios 16 RTX 4080",
                SeoMetaDescription = "Laptop gaming Predator Helios 16 màn Mini LED tại TVS Computer.",
                SeoKeywords = "Acer,Predator,Helios 16,RTX 4080",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 2.5m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("5c01d1df-a436-46ee-bfa9-5b739d53295d"),
                Name = "Gigabyte AORUS 15X",
                Slug = "gigabyte-aorus-15x",
                Sku = "GB-AORUS-15X",
                PriceOriginal = 45990000m,
                PriceSell = 41990000m,
                DiscountPercent = 8.7m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 10,
                LowStockThreshold = 3,
                ShortDescription = "AORUS 15X với màn 165Hz, RTX 4080 và hệ thống tản WINDFORCE Infinity.",
                Description = "Gigabyte AORUS 15X trang bị Intel Core i9-13900HX, RTX 4080, RAM 32GB, SSD 1TB.",
                CategoryId = categoryLookup["laptop-gaming"],
                BrandId = brandLookup["gigabyte"],
                SeoMetaTitle = "Gigabyte AORUS 15X RTX 4080",
                SeoMetaDescription = "Laptop gaming Gigabyte AORUS 15X hiệu năng cao tại TVS Computer.",
                SeoKeywords = "Gigabyte,AORUS 15X,RTX 4080",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 2.6m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"),
                Name = "TVS Creator Pro Z790 Workstation",
                Slug = "tvs-creator-pro-z790",
                Sku = "TVS-WS-Z790",
                PriceOriginal = 64990000m,
                PriceSell = 59990000m,
                DiscountPercent = 7.7m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 6,
                LowStockThreshold = 2,
                ShortDescription = "Workstation dựng hình 4K với RTX 4080 Super và CPU Intel Core i9.",
                Description = "Bộ PC workstation tùy chỉnh Z790: Core i9-14900K, RTX 4080 Super, RAM 64GB DDR5, SSD 2TB + HDD 4TB, nguồn 1000W Platinum.",
                CategoryId = categoryLookup["pc-workstation"],
                BrandId = brandLookup["msi"],
                SeoMetaTitle = "Workstation Creator Pro Z790",
                SeoMetaDescription = "PC workstation dựng phim, render 3D với RTX 4080 Super tại TVS Computer.",
                SeoKeywords = "Workstation,Render,RTX 4080 Super",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 12.5m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("13f5ff76-8751-4f24-b336-900d43a7f2af"),
                Name = "TVS Cyber Raptor Gaming PC",
                Slug = "tvs-cyber-raptor-gaming-pc",
                Sku = "TVS-GAME-RAPTOR",
                PriceOriginal = 52990000m,
                PriceSell = 48990000m,
                DiscountPercent = 7.6m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 9,
                LowStockThreshold = 3,
                ShortDescription = "PC gaming RTX 4090, Ryzen 9, tản nước custom RGB.",
                Description = "Cấu hình: Ryzen 9 7950X3D, RTX 4090 24GB, RAM 64GB DDR5, SSD 2TB, PSU 1200W, tản nước custom Lian Li.",
                CategoryId = categoryLookup["pc-gaming"],
                BrandId = brandLookup["nvidia"],
                SeoMetaTitle = "PC gaming RTX 4090 Cyber Raptor",
                SeoMetaDescription = "Dàn PC gaming cao cấp với RTX 4090, Ryzen 9 tại TVS Computer.",
                SeoKeywords = "PC gaming,RTX 4090,Ryzen 9",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 14.0m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("9cf5b582-1d67-4cde-b693-18495df2da13"),
                Name = "Intel Core i9-14900K",
                Slug = "intel-core-i9-14900k",
                Sku = "INT-I9-14900K",
                PriceOriginal = 16990000m,
                PriceSell = 15990000m,
                DiscountPercent = 5.9m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 40,
                LowStockThreshold = 10,
                ShortDescription = "CPU Intel Core i9-14900K 24 nhân, xung boost 6.0GHz.",
                Description = "Intel Core i9-14900K với 24 nhân 32 luồng, hỗ trợ DDR5, PCIe 5.0, phù hợp gaming & creator.",
                CategoryId = categoryLookup["cpu"],
                BrandId = brandLookup["intel"],
                SeoMetaTitle = "CPU Intel Core i9-14900K",
                SeoMetaDescription = "CPU Intel Core i9-14900K chính hãng, hiệu năng đỉnh cao tại TVS Computer.",
                SeoKeywords = "Intel,Core i9,14900K,CPU",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 0.5m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("f5db51be-6a5d-44f4-8d37-478255537c65"),
                Name = "AMD Ryzen 9 7950X",
                Slug = "amd-ryzen-9-7950x",
                Sku = "AMD-R9-7950X",
                PriceOriginal = 16490000m,
                PriceSell = 14990000m,
                DiscountPercent = 9.1m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 35,
                LowStockThreshold = 10,
                ShortDescription = "CPU Ryzen 9 7950X 16 nhân kiến trúc Zen 4.",
                Description = "AMD Ryzen 9 7950X với 16 nhân 32 luồng, TDP 170W, hỗ trợ PCIe 5.0 & DDR5, phù hợp render & gaming.",
                CategoryId = categoryLookup["cpu"],
                BrandId = brandLookup["amd"],
                SeoMetaTitle = "CPU AMD Ryzen 9 7950X",
                SeoMetaDescription = "CPU AMD Ryzen 9 7950X chính hãng, hiệu năng tối ưu cho creator tại TVS Computer.",
                SeoKeywords = "AMD,Ryzen 9,7950X,CPU",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 0.5m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"),
                Name = "NVIDIA GeForce RTX 4090 Founders Edition",
                Slug = "nvidia-geforce-rtx-4090-founders",
                Sku = "NV-RTX4090-FE",
                PriceOriginal = 62990000m,
                PriceSell = 61990000m,
                DiscountPercent = 1.6m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 12,
                LowStockThreshold = 4,
                ShortDescription = "Card đồ họa RTX 4090 FE 24GB GDDR6X – hiệu năng đỉnh cao 4K/8K.",
                Description = "NVIDIA GeForce RTX 4090 Founders Edition với kiến trúc Ada Lovelace, 16384 CUDA cores, DLSS 3, hỗ trợ 4 màn hình 8K.",
                CategoryId = categoryLookup["gpu"],
                BrandId = brandLookup["nvidia"],
                SeoMetaTitle = "NVIDIA GeForce RTX 4090 Founders Edition",
                SeoMetaDescription = "Card đồ họa RTX 4090 FE chính hãng, hiệu năng đồ họa đỉnh cao tại TVS Computer.",
                SeoKeywords = "NVIDIA,RTX 4090,Founders Edition,GPU",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 2.3m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"),
                Name = "ASUS TUF Gaming RTX 4070 Ti OC",
                Slug = "asus-tuf-gaming-rtx-4070-ti-oc",
                Sku = "AS-RTX4070TI-TUF",
                PriceOriginal = 32990000m,
                PriceSell = 30990000m,
                DiscountPercent = 6.1m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 18,
                LowStockThreshold = 6,
                ShortDescription = "Card đồ họa ASUS TUF RTX 4070 Ti OC với hệ thống tản Axial-Tech.",
                Description = "ASUS TUF Gaming RTX 4070 Ti OC 12GB GDDR6X, xung boost 2730MHz, tấm backplate kim loại, 3 quạt Axial-Tech.",
                CategoryId = categoryLookup["gpu"],
                BrandId = brandLookup["asus"],
                SeoMetaTitle = "ASUS TUF Gaming RTX 4070 Ti OC",
                SeoMetaDescription = "Card đồ họa ASUS TUF RTX 4070 Ti OC chính hãng tại TVS Computer.",
                SeoKeywords = "ASUS,TUF,RTX 4070 Ti,GPU",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 1.8m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"),
                Name = "Corsair Vengeance RGB DDR5 32GB (2x16GB) 6000MHz",
                Slug = "corsair-vengeance-rgb-ddr5-32gb-6000",
                Sku = "COR-DDR5-32GB-6000",
                PriceOriginal = 4499000m,
                PriceSell = 3999000m,
                DiscountPercent = 11.1m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 50,
                LowStockThreshold = 12,
                ShortDescription = "Kit RAM Corsair Vengeance RGB DDR5 32GB bus 6000MHz.",
                Description = "Corsair Vengeance RGB DDR5 với IC chọn lọc, hỗ trợ Intel XMP 3.0, tản nhiệt nhôm và iCUE RGB.",
                CategoryId = categoryLookup["ram"],
                BrandId = brandLookup["corsair"],
                SeoMetaTitle = "Corsair Vengeance RGB DDR5 32GB 6000MHz",
                SeoMetaDescription = "RAM Corsair Vengeance RGB DDR5 32GB bus 6000MHz chính hãng tại TVS Computer.",
                SeoKeywords = "Corsair,Vengeance,DDR5,RAM",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 0.4m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("d8a66d65-3432-4b46-88b3-4891e26ad336"),
                Name = "Samsung 990 Pro 1TB NVMe PCIe 4.0",
                Slug = "samsung-990-pro-1tb",
                Sku = "SAM-990PRO-1TB",
                PriceOriginal = 4999000m,
                PriceSell = 4499000m,
                DiscountPercent = 10.0m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 60,
                LowStockThreshold = 15,
                ShortDescription = "SSD Samsung 990 Pro 1TB tốc độ đọc 7450MB/s.",
                Description = "Samsung 990 Pro sử dụng bộ nhớ V-NAND thế hệ mới, hỗ trợ phần mềm Magician, phù hợp gaming & creator.",
                CategoryId = categoryLookup["ssd"],
                BrandId = brandLookup["samsung"],
                SeoMetaTitle = "Samsung 990 Pro 1TB NVMe",
                SeoMetaDescription = "SSD Samsung 990 Pro 1TB PCIe 4.0 chính hãng tại TVS Computer.",
                SeoKeywords = "Samsung,990 Pro,SSD,NVMe",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 0.2m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("caa8dd12-73f6-4f47-a891-0652ddbd0c56"),
                Name = "WD Black SN850X 2TB NVMe PCIe 4.0",
                Slug = "wd-black-sn850x-2tb",
                Sku = "WD-SN850X-2TB",
                PriceOriginal = 6999000m,
                PriceSell = 6299000m,
                DiscountPercent = 10.0m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 45,
                LowStockThreshold = 12,
                ShortDescription = "SSD WD Black SN850X 2TB dành cho game thủ chuyên nghiệp.",
                Description = "WD Black SN850X đạt tốc độ đọc 7300MB/s, đi kèm Dashboard kiểm soát nhiệt độ, tương thích PS5.",
                CategoryId = categoryLookup["ssd"],
                BrandId = brandLookup["western-digital"],
                SeoMetaTitle = "WD Black SN850X 2TB NVMe",
                SeoMetaDescription = "SSD WD Black SN850X 2TB chính hãng, hiệu năng tối đa tại TVS Computer.",
                SeoKeywords = "Western Digital,WD Black,SN850X,SSD",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 0.2m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("9777084f-78f5-4f9b-9af5-7782251c1c97"),
                Name = "LG UltraGear 27GP950 4K 144Hz",
                Slug = "lg-ultragear-27gp950-4k",
                Sku = "LG-27GP950",
                PriceOriginal = 24990000m,
                PriceSell = 21990000m,
                DiscountPercent = 12.0m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 16,
                LowStockThreshold = 4,
                ShortDescription = "Màn hình gaming LG UltraGear 27GP950 4K Nano IPS 144Hz.",
                Description = "LG UltraGear 27GP950 hỗ trợ HDMI 2.1, G-Sync Compatible, HDR600, phù hợp chơi console & PC.",
                CategoryId = categoryLookup["monitor"],
                BrandId = brandLookup["lg"],
                SeoMetaTitle = "LG UltraGear 27GP950 4K 144Hz",
                SeoMetaDescription = "Màn hình gaming LG UltraGear 27GP950 4K Nano IPS tại TVS Computer.",
                SeoKeywords = "LG,UltraGear,27GP950,Monitor",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 5.1m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("403f2d30-3e21-4652-86b8-409775d390d4"),
                Name = "Dell UltraSharp U2723QE 4K USB-C Hub",
                Slug = "dell-ultrasharp-u2723qe",
                Sku = "DE-U2723QE",
                PriceOriginal = 23990000m,
                PriceSell = 20990000m,
                DiscountPercent = 12.5m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 14,
                LowStockThreshold = 4,
                ShortDescription = "Màn hình Dell UltraSharp U2723QE IPS Black 4K tích hợp USB-C Hub.",
                Description = "Dell U2723QE 27\", 4K, hỗ trợ USB-C 90W Power Delivery, Hub RJ45, màu sắc chuẩn Delta E < 2.",
                CategoryId = categoryLookup["monitor"],
                BrandId = brandLookup["dell"],
                SeoMetaTitle = "Dell UltraSharp U2723QE 4K",
                SeoMetaDescription = "Màn hình văn phòng cao cấp Dell UltraSharp U2723QE USB-C Hub tại TVS Computer.",
                SeoKeywords = "Dell,UltraSharp,U2723QE,Monitor",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 6.0m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Product
            {
                ProductId = Guid.Parse("829af3be-473d-4407-a1b4-221cefcbb40f"),
                Name = "Logitech MX Master 3S",
                Slug = "logitech-mx-master-3s",
                Sku = "LOGI-MX-3S",
                PriceOriginal = 2999000m,
                PriceSell = 2699000m,
                DiscountPercent = 10.0m,
                AvailabilityStatus = ProductAvailabilityStatus.InStock,
                StockQty = 80,
                LowStockThreshold = 20,
                ShortDescription = "Chuột không dây Logitech MX Master 3S với cảm biến 8K DPI.",
                Description = "MX Master 3S hỗ trợ MagSpeed, kết nối Bluetooth/Logi Bolt, pin 70 ngày, thích hợp cho dân văn phòng & thiết kế.",
                CategoryId = categoryLookup["peripheral"],
                BrandId = brandLookup["logitech"],
                SeoMetaTitle = "Logitech MX Master 3S chính hãng",
                SeoMetaDescription = "Chuột không dây Logitech MX Master 3S cảm biến 8K DPI tại TVS Computer.",
                SeoKeywords = "Logitech,MX Master 3S,Chuột không dây",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                ShippingWeight = 0.35m,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }
        };
        builder.Entity<Product>().HasData(products);

        var productImages = new[]
        {
            new ProductImage
            {
                ProductImageId = Guid.Parse("1360df1f-6e4d-4f9a-8f74-27a1edb7bfc6"),
                ProductId = Guid.Parse("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"),
                ImagePath = "/uploads/products/laptops/dell-xps-13-9315.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("b0a62e38-2f45-4d68-a595-c088709c2bc8"),
                ProductId = Guid.Parse("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"),
                ImagePath = "/uploads/products/laptops/hp-spectre-x360-14.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("52cf9733-b19c-4de8-8ad6-7fd3be5bb4f9"),
                ProductId = Guid.Parse("d229df2c-637e-4af7-8f8b-864add863e61"),
                ImagePath = "/uploads/products/laptops/lenovo-thinkpad-x1-carbon-gen11.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("6fd12870-4352-40fa-9e64-33c4e0fb89fa"),
                ProductId = Guid.Parse("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"),
                ImagePath = "/uploads/products/laptops/asus-zenbook-14-oled.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("58de9845-f5f9-4ed8-a809-54a22be8fa95"),
                ProductId = Guid.Parse("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"),
                ImagePath = "/uploads/products/laptops/asus-rog-strix-g16.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("b295b7f6-4933-4ae4-99cb-944da733e071"),
                ProductId = Guid.Parse("7d65f277-8ee0-4565-929e-b3560e1ec8c8"),
                ImagePath = "/uploads/products/laptops/msi-raider-ge78-hx.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("969e3d2b-08c0-4f17-8ddb-36b4d598608a"),
                ProductId = Guid.Parse("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"),
                ImagePath = "/uploads/products/laptops/acer-predator-helios-16.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("4f1f8f29-0c08-4f96-a707-1e5f7b57e421"),
                ProductId = Guid.Parse("5c01d1df-a436-46ee-bfa9-5b739d53295d"),
                ImagePath = "/uploads/products/laptops/gigabyte-aorus-15x.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("4c2ddda2-3c53-4b2f-8c8f-27824269a1f0"),
                ProductId = Guid.Parse("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"),
                ImagePath = "/uploads/products/pcs/tvs-creator-pro-z790.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("5bd0b71a-6c5c-4e63-a4db-ba4ac3b2de6d"),
                ProductId = Guid.Parse("13f5ff76-8751-4f24-b336-900d43a7f2af"),
                ImagePath = "/uploads/products/pcs/tvs-cyber-raptor.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("f067217d-6f53-49a3-b3ed-74f8ec5eeff3"),
                ProductId = Guid.Parse("9cf5b582-1d67-4cde-b693-18495df2da13"),
                ImagePath = "/uploads/products/components/intel-core-i9-14900k.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("3d801394-fa3a-421e-9195-3e92228cf383"),
                ProductId = Guid.Parse("f5db51be-6a5d-44f4-8d37-478255537c65"),
                ImagePath = "/uploads/products/components/amd-ryzen-9-7950x.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("7c11a84c-8faf-4175-8ca2-5b6f961f544b"),
                ProductId = Guid.Parse("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"),
                ImagePath = "/uploads/products/gpu/nvidia-rtx-4090-fe.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("6a6ae82a-6c47-47f4-aebc-5e31191b21d5"),
                ProductId = Guid.Parse("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"),
                ImagePath = "/uploads/products/gpu/asus-tuf-rtx-4070-ti.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("1c0851a5-1ba2-4574-91c4-2dae0aa2303a"),
                ProductId = Guid.Parse("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"),
                ImagePath = "/uploads/products/components/corsair-vengeance-ddr5-32gb.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("a2a88310-9f38-4a70-90df-8c7a58b63e97"),
                ProductId = Guid.Parse("d8a66d65-3432-4b46-88b3-4891e26ad336"),
                ImagePath = "/uploads/products/components/samsung-990-pro-1tb.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("64ec4f9c-9114-4c08-9dc4-5c45aba30e83"),
                ProductId = Guid.Parse("caa8dd12-73f6-4f47-a891-0652ddbd0c56"),
                ImagePath = "/uploads/products/components/wd-black-sn850x-2tb.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("3ce2ac1f-3ca1-4478-8e16-78de3b35a166"),
                ProductId = Guid.Parse("9777084f-78f5-4f9b-9af5-7782251c1c97"),
                ImagePath = "/uploads/products/monitors/lg-ultragear-27gp950.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("5f6f60f3-2be8-4556-a985-9299d5404ab9"),
                ProductId = Guid.Parse("403f2d30-3e21-4652-86b8-409775d390d4"),
                ImagePath = "/uploads/products/monitors/dell-ultrasharp-u2723qe.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new ProductImage
            {
                ProductImageId = Guid.Parse("be2d1cf0-fa0b-4b02-91a0-a1dc9e408a2c"),
                ProductId = Guid.Parse("829af3be-473d-4407-a1b4-221cefcbb40f"),
                ImagePath = "/uploads/products/peripherals/logitech-mx-master-3s.jpg",
                IsPrimary = true,
                DisplayOrder = 1,
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }
        };
        builder.Entity<ProductImage>().HasData(productImages);

        var specifications = new[]
        {
            // Dell XPS 13 9315
            new ProductSpecification { ProductSpecificationId = Guid.Parse("1fb8d2a0-0a6a-4d4d-9f12-0ff35b8d0e6a"), ProductId = Guid.Parse("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), Label = "CPU", Value = "Intel Core i7-1360P (12 nhân, 4.9GHz)", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("2ac3d54d-5cb3-4d3c-9e72-bd1b8c8c1f4e"), ProductId = Guid.Parse("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), Label = "RAM", Value = "16GB LPDDR5 5200MHz", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("6b5a3bfc-5e7f-4c6e-86dc-6bbf3e98a2bd"), ProductId = Guid.Parse("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), Label = "Lưu trữ", Value = "SSD 512GB PCIe 4.0", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("77b2e5da-8cf9-4487-9d05-07af6cc6bb6f"), ProductId = Guid.Parse("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), Label = "Màn hình", Value = "13.4\" FHD+ InfinityEdge, 500 nits", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // HP Spectre x360 14
            new ProductSpecification { ProductSpecificationId = Guid.Parse("61c61cf5-2499-4f0a-a5c9-a5dc6c991a20"), ProductId = Guid.Parse("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), Label = "CPU", Value = "Intel Core i7-1355U (10 nhân, 5.0GHz)", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("2db5f8ab-9c31-4c71-8f88-4a5f6bb47e33"), ProductId = Guid.Parse("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), Label = "RAM", Value = "16GB LPDDR4x 4266MHz", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("8a79cdd1-9fb4-4d65-a5c9-9a6c4d5e8f60"), ProductId = Guid.Parse("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), Label = "Lưu trữ", Value = "SSD 1TB PCIe 4.0", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("d2e20a8c-8baf-43da-9170-43e066d6640e"), ProductId = Guid.Parse("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), Label = "Màn hình", Value = "13.5\" OLED 3K2K cảm ứng, 100% DCI-P3", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Lenovo ThinkPad X1 Carbon Gen 11
            new ProductSpecification { ProductSpecificationId = Guid.Parse("f2e947d7-58b9-4b78-9c0a-424c2331322f"), ProductId = Guid.Parse("d229df2c-637e-4af7-8f8b-864add863e61"), Label = "CPU", Value = "Intel Core i7-1370P vPro", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("f62b6322-4f0d-45c6-b9c4-0bdf8a1dd7bf"), ProductId = Guid.Parse("d229df2c-637e-4af7-8f8b-864add863e61"), Label = "RAM", Value = "32GB LPDDR5 6000MHz", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("3c23ed1d-3bfb-44ed-bc70-0f2b20de75df"), ProductId = Guid.Parse("d229df2c-637e-4af7-8f8b-864add863e61"), Label = "Lưu trữ", Value = "SSD 1TB PCIe 4.0", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("de623af1-0a9d-4e3d-8c44-68450c77f0a7"), ProductId = Guid.Parse("d229df2c-637e-4af7-8f8b-864add863e61"), Label = "Màn hình", Value = "14\" 2.8K (2880x1800) 400 nits", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // ASUS ZenBook 14 OLED
            new ProductSpecification { ProductSpecificationId = Guid.Parse("95d8f1f8-97ee-4f99-9f30-5451b6ad2fa1"), ProductId = Guid.Parse("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), Label = "CPU", Value = "Intel Core i7-1360P", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("9efb9ba4-69b7-4e2b-81e8-37d7726470cb"), ProductId = Guid.Parse("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), Label = "RAM", Value = "16GB LPDDR5 4800MHz", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("693ef0d7-cc20-4a2d-80b7-760297e8b66a"), ProductId = Guid.Parse("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), Label = "Lưu trữ", Value = "SSD 512GB PCIe 4.0", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("c7d80e9b-8a2c-49ad-9bb0-42bf9d0f808b"), ProductId = Guid.Parse("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), Label = "Màn hình", Value = "14\" OLED 2.8K 90Hz, 100% DCI-P3", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // ASUS ROG Strix G16
            new ProductSpecification { ProductSpecificationId = Guid.Parse("f2a20d84-2d38-44c8-8d6d-1e044b2d35b5"), ProductId = Guid.Parse("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), Label = "CPU", Value = "Intel Core i9-14900HX", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("7d8a0b4d-d1c2-4f9b-88d7-58cf48dbea23"), ProductId = Guid.Parse("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), Label = "GPU", Value = "NVIDIA GeForce RTX 4070 8GB", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("d0e8e8d7-2300-4df3-9f69-1b9d8a1c2f0a"), ProductId = Guid.Parse("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), Label = "RAM", Value = "32GB DDR5 5600MHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("7b8d5f18-4113-45f3-9354-7c3b6d96488c"), ProductId = Guid.Parse("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), Label = "Màn hình", Value = "16\" QHD 240Hz, 100% DCI-P3", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // MSI Raider GE78 HX
            new ProductSpecification { ProductSpecificationId = Guid.Parse("f33746cf-09d2-4b54-a2a7-b3146fbd9e59"), ProductId = Guid.Parse("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), Label = "CPU", Value = "Intel Core i9-14900HX", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("15f50d8b-4f0d-4d25-bcda-b5db2bcbf3fb"), ProductId = Guid.Parse("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), Label = "GPU", Value = "NVIDIA GeForce RTX 4080 12GB", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("a8d6a1d9-8f48-4c7f-91f0-52c28bb459e9"), ProductId = Guid.Parse("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), Label = "RAM", Value = "32GB DDR5 5600MHz (2x16GB)", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("e4b3c9e4-b4cc-49fa-ba50-46d4284a5e00"), ProductId = Guid.Parse("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), Label = "Màn hình", Value = "17\" QHD+ 240Hz, 100% DCI-P3", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Acer Predator Helios 16
            new ProductSpecification { ProductSpecificationId = Guid.Parse("0b22a0cf-0569-4d6a-9d23-7c8fdfb5b1cc"), ProductId = Guid.Parse("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), Label = "CPU", Value = "Intel Core i9-13900HX", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("6f4e4b7a-4e73-4bc9-92a2-c1ba85b5d303"), ProductId = Guid.Parse("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), Label = "GPU", Value = "NVIDIA GeForce RTX 4080 12GB", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("b6f8ce87-7a59-4d8a-9d66-7f80ad403a6c"), ProductId = Guid.Parse("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), Label = "RAM", Value = "32GB DDR5 5600MHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("81d5d6f6-f734-4960-803b-68b1f96defcb"), ProductId = Guid.Parse("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), Label = "Màn hình", Value = "16\" Mini LED 250Hz, 1000 nits", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Gigabyte AORUS 15X
            new ProductSpecification { ProductSpecificationId = Guid.Parse("a6f81043-d8cd-4f97-bc30-9c751d23d6b7"), ProductId = Guid.Parse("5c01d1df-a436-46ee-bfa9-5b739d53295d"), Label = "CPU", Value = "Intel Core i9-13900HX", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("8259a3ac-5d80-4c47-b716-d7df3e57626f"), ProductId = Guid.Parse("5c01d1df-a436-46ee-bfa9-5b739d53295d"), Label = "GPU", Value = "NVIDIA GeForce RTX 4080 12GB", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("c0b18e90-152e-4aa9-8f3c-1a7d09dbdcef"), ProductId = Guid.Parse("5c01d1df-a436-46ee-bfa9-5b739d53295d"), Label = "RAM", Value = "32GB DDR5 5600MHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("0c24fc02-fd77-41ad-9dba-2a1bbf9d5bd5"), ProductId = Guid.Parse("5c01d1df-a436-46ee-bfa9-5b739d53295d"), Label = "Màn hình", Value = "15.6\" QHD 165Hz, 100% DCI-P3", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // TVS Creator Pro Z790
            new ProductSpecification { ProductSpecificationId = Guid.Parse("4b4d231c-9fa2-4d41-b8f0-70fbcc1a916a"), ProductId = Guid.Parse("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), Label = "CPU", Value = "Intel Core i9-14900K", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("b95ac21b-c6c4-43c5-8dd7-fd1c1dce3e49"), ProductId = Guid.Parse("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), Label = "GPU", Value = "NVIDIA RTX 4080 Super 16GB", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("c63bbc34-8939-4b80-916e-4cf13aacd4f7"), ProductId = Guid.Parse("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), Label = "RAM", Value = "64GB DDR5 6000MHz (4x16GB)", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("d6b6f0a6-ef65-4c75-8c8a-53d8a0c27f57"), ProductId = Guid.Parse("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), Label = "Lưu trữ", Value = "SSD 2TB NVMe + HDD 4TB 7200rpm", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // TVS Cyber Raptor Gaming PC
            new ProductSpecification { ProductSpecificationId = Guid.Parse("7f0e2c3b-b2f6-4d40-9d50-7f34af2d9820"), ProductId = Guid.Parse("13f5ff76-8751-4f24-b336-900d43a7f2af"), Label = "CPU", Value = "AMD Ryzen 9 7950X3D", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("e3bcbf83-f1bf-4f38-a8d7-1cc362777bc7"), ProductId = Guid.Parse("13f5ff76-8751-4f24-b336-900d43a7f2af"), Label = "GPU", Value = "NVIDIA GeForce RTX 4090 24GB", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("b3dd6434-1c55-4273-a76b-e1f3b29ef7c6"), ProductId = Guid.Parse("13f5ff76-8751-4f24-b336-900d43a7f2af"), Label = "RAM", Value = "64GB DDR5 6000MHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("7de45313-6f06-4505-9c2a-1d6416b76b4c"), ProductId = Guid.Parse("13f5ff76-8751-4f24-b336-900d43a7f2af"), Label = "Tản nhiệt", Value = "Custom loop Lian Li RGB", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Intel Core i9-14900K
            new ProductSpecification { ProductSpecificationId = Guid.Parse("c6c373a3-55b2-4db4-9e32-d0cb0e8f84c8"), ProductId = Guid.Parse("9cf5b582-1d67-4cde-b693-18495df2da13"), Label = "Kiến trúc", Value = "Intel 7, Raptor Lake Refresh", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("78cd5d1e-1df4-4ad6-9476-2dff0b87532a"), ProductId = Guid.Parse("9cf5b582-1d67-4cde-b693-18495df2da13"), Label = "Số nhân / luồng", Value = "24 nhân / 32 luồng", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("d802c944-4d44-4e1d-81a2-9761f1046e87"), ProductId = Guid.Parse("9cf5b582-1d67-4cde-b693-18495df2da13"), Label = "Xung cơ bản", Value = "P-core 3.2GHz / E-core 2.4GHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("a3b2d21e-1501-46f3-91a2-b7d85de510fa"), ProductId = Guid.Parse("9cf5b582-1d67-4cde-b693-18495df2da13"), Label = "Socket", Value = "LGA1700", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // AMD Ryzen 9 7950X
            new ProductSpecification { ProductSpecificationId = Guid.Parse("0ab3d86d-7b43-4e24-8a83-1fb682a9d3a9"), ProductId = Guid.Parse("f5db51be-6a5d-44f4-8d37-478255537c65"), Label = "Kiến trúc", Value = "Zen 4, 5nm", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("f3b8a422-7cc7-4c23-a61b-5b3dfeb314b7"), ProductId = Guid.Parse("f5db51be-6a5d-44f4-8d37-478255537c65"), Label = "Số nhân / luồng", Value = "16 nhân / 32 luồng", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("9d5c3ac9-7270-4e82-914b-625944f2c5bb"), ProductId = Guid.Parse("f5db51be-6a5d-44f4-8d37-478255537c65"), Label = "Xung boost", Value = "Tối đa 5.7GHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("94dbd73d-9f75-4f6b-8d9f-2d2a3e3b9e0e"), ProductId = Guid.Parse("f5db51be-6a5d-44f4-8d37-478255537c65"), Label = "Socket", Value = "AM5", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // NVIDIA GeForce RTX 4090 FE
            new ProductSpecification { ProductSpecificationId = Guid.Parse("e09bdd49-173a-43a8-bb1d-a1d9010fe4d4"), ProductId = Guid.Parse("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), Label = "CUDA cores", Value = "16,384", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("5d3eea3a-8485-4c2d-8040-35ba0c9ed0b3"), ProductId = Guid.Parse("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), Label = "VRAM", Value = "24GB GDDR6X 384-bit", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("5c0f3d66-0df8-4d9b-9d12-12547695798c"), ProductId = Guid.Parse("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), Label = "Xung boost", Value = "2520MHz", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("b37ae206-f4e1-4d49-9487-667e7d3b8b7d"), ProductId = Guid.Parse("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), Label = "Nguồn khuyến nghị", Value = "850W trở lên (3x8-pin)", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // ASUS TUF Gaming RTX 4070 Ti OC
            new ProductSpecification { ProductSpecificationId = Guid.Parse("e4f311e8-6bb8-4f6a-a692-9e0f6d5e735e"), ProductId = Guid.Parse("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), Label = "CUDA cores", Value = "7,680", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("eeb3eb5e-6c4c-4d60-8e05-9c2d57988f38"), ProductId = Guid.Parse("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), Label = "VRAM", Value = "12GB GDDR6X 192-bit", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("acb3f18f-6c05-4f16-b5e6-23a22d7d25e3"), ProductId = Guid.Parse("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), Label = "Xung boost", Value = "2730MHz (OC Mode)", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("b6e3a5f9-4f61-467d-ac99-7142ab2de64e"), ProductId = Guid.Parse("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), Label = "Nguồn khuyến nghị", Value = "750W trở lên", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Corsair Vengeance RGB DDR5 32GB
            new ProductSpecification { ProductSpecificationId = Guid.Parse("fb7a1b76-407a-4c9b-8c51-1c8a5eb8f6c2"), ProductId = Guid.Parse("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), Label = "Dung lượng", Value = "32GB (2x16GB)", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("59faf6b0-07d9-4a24-96c2-c8b0f3c98d7a"), ProductId = Guid.Parse("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), Label = "Tốc độ", Value = "6000MHz CL36", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("2f6f3cc8-2513-49fe-87f2-539e0e861f64"), ProductId = Guid.Parse("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), Label = "Điện áp", Value = "1.35V", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("06e8b6f5-bc15-45fc-b7fa-9a19541b3c27"), ProductId = Guid.Parse("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), Label = "Tính năng", Value = "Corsair iCUE RGB, Intel XMP 3.0", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Samsung 990 Pro 1TB
            new ProductSpecification { ProductSpecificationId = Guid.Parse("f3d97d0e-91ce-4ae3-9f70-5a8f9fdfc1c2"), ProductId = Guid.Parse("d8a66d65-3432-4b46-88b3-4891e26ad336"), Label = "Chuẩn giao tiếp", Value = "NVMe PCIe 4.0 x4", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("bb902d3e-7317-4d72-8898-7f0c1f90f015"), ProductId = Guid.Parse("d8a66d65-3432-4b46-88b3-4891e26ad336"), Label = "Tốc độ đọc", Value = "Tối đa 7450MB/s", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("a5c8e4f0-4f5a-41c1-8e5a-d39e5eb4b52d"), ProductId = Guid.Parse("d8a66d65-3432-4b46-88b3-4891e26ad336"), Label = "Tốc độ ghi", Value = "Tối đa 6900MB/s", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("5db3f7f4-30fd-45b4-8b4f-9e6b7f9e0f3e"), ProductId = Guid.Parse("d8a66d65-3432-4b46-88b3-4891e26ad336"), Label = "Form factor", Value = "M.2 2280, có heatsink", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // WD Black SN850X 2TB
            new ProductSpecification { ProductSpecificationId = Guid.Parse("1b7a4d52-6a77-4c71-9a3d-9d2ef0dbf06b"), ProductId = Guid.Parse("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), Label = "Chuẩn giao tiếp", Value = "NVMe PCIe 4.0 x4", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("507a3cf4-3e08-43a0-874b-4f0a4b659832"), ProductId = Guid.Parse("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), Label = "Tốc độ đọc", Value = "Tối đa 7300MB/s", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("8f20f5f3-d47a-4a50-90d2-fb4014cf3454"), ProductId = Guid.Parse("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), Label = "Tốc độ ghi", Value = "Tối đa 6600MB/s", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("1d5379b6-4c13-4bd1-9b02-8d980a56a6dc"), ProductId = Guid.Parse("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), Label = "Tính năng", Value = "WD Dashboard, Game Mode 2.0", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // LG UltraGear 27GP950
            new ProductSpecification { ProductSpecificationId = Guid.Parse("4fc0f3fa-4f63-4d85-b4cc-c4be980f0d40"), ProductId = Guid.Parse("9777084f-78f5-4f9b-9af5-7782251c1c97"), Label = "Kích thước", Value = "27\" Nano IPS", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("d30f28d5-5b56-4d3e-87e0-4d2eaf6670a6"), ProductId = Guid.Parse("9777084f-78f5-4f9b-9af5-7782251c1c97"), Label = "Độ phân giải", Value = "3840 x 2160 (4K UHD)", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("5ca4a436-3db2-43a2-ace2-09ef6db45ad6"), ProductId = Guid.Parse("9777084f-78f5-4f9b-9af5-7782251c1c97"), Label = "Tần số quét", Value = "144Hz (OC 160Hz), 1ms GTG", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("6f57efc8-7da6-4703-92f1-5b8b8a3a8b91"), ProductId = Guid.Parse("9777084f-78f5-4f9b-9af5-7782251c1c97"), Label = "Cổng kết nối", Value = "2x HDMI 2.1, 1x DisplayPort 1.4, USB 3.0", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Dell UltraSharp U2723QE
            new ProductSpecification { ProductSpecificationId = Guid.Parse("d61a9405-e07f-4f5f-86f1-3580e4137700"), ProductId = Guid.Parse("403f2d30-3e21-4652-86b8-409775d390d4"), Label = "Kích thước", Value = "27\" IPS Black", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("4d6df7d6-7f8a-49bc-bb5d-db13d9f7c308"), ProductId = Guid.Parse("403f2d30-3e21-4652-86b8-409775d390d4"), Label = "Độ phân giải", Value = "3840 x 2160 (4K UHD)", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("c3c98538-88a7-41a9-8c77-4b30d3418c0e"), ProductId = Guid.Parse("403f2d30-3e21-4652-86b8-409775d390d4"), Label = "Độ phủ màu", Value = "100% sRGB, 98% DCI-P3", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("c139b5d7-d6b7-4bfe-8f4a-89e49215f179"), ProductId = Guid.Parse("403f2d30-3e21-4652-86b8-409775d390d4"), Label = "Kết nối", Value = "USB-C 90W PD, RJ45, DisplayPort, HDMI", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },

            // Logitech MX Master 3S
            new ProductSpecification { ProductSpecificationId = Guid.Parse("8a4e3f78-53a6-4b09-8a6f-0c1a1a1529de"), ProductId = Guid.Parse("829af3be-473d-4407-a1b4-221cefcbb40f"), Label = "Cảm biến", Value = "Darkfield 8K DPI", DisplayOrder = 1, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("4ae07d4f-0df4-44f8-a168-83c3480a53d5"), ProductId = Guid.Parse("829af3be-473d-4407-a1b4-221cefcbb40f"), Label = "Kết nối", Value = "Bluetooth Low Energy / Logi Bolt", DisplayOrder = 2, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("5f3e4fbd-3a5c-4c7f-9ad2-2c64d6fbd5c3"), ProductId = Guid.Parse("829af3be-473d-4407-a1b4-221cefcbb40f"), Label = "Pin", Value = "Sạc USB-C, dùng 70 ngày", DisplayOrder = 3, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null },
            new ProductSpecification { ProductSpecificationId = Guid.Parse("27c1fc85-54bc-4a12-b886-e80dd4beb135"), ProductId = Guid.Parse("829af3be-473d-4407-a1b4-221cefcbb40f"), Label = "Tính năng", Value = "MagSpeed, Flow đa thiết bị", DisplayOrder = 4, CreatedAt = createdAt, CreatedBy = systemUserId, IsDeleted = false, DeletedAt = null, DeletedBy = null, UpdatedAt = null, UpdatedBy = null }
        };
        builder.Entity<ProductSpecification>().HasData(specifications);

        var promotions = new[]
        {
            new Promotion
            {
                PromotionId = Guid.Parse("1b6a66f7-ec45-4a91-ba24-5be1e5f96365"),
                Name = "Chào khách hàng mới",
                Code = "WELCOME10",
                Description = "Giảm 10% tối đa 3.000.000đ cho đơn hàng đầu tiên.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 10m,
                MinimumOrderAmount = 5000000m,
                MaxUsage = 1000,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Chỉ áp dụng cho đơn hàng đầu tiên, không áp dụng cùng chương trình khác.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null,
                IsForFirstPurchase = true
            },
            new Promotion
            {
                PromotionId = Guid.Parse("eca0a6b3-5d7b-4d8a-9ef7-2f31f4a5c929"),
                Name = "Miễn phí vận chuyển đơn từ 5 triệu",
                Code = "FREESHIP50",
                Description = "Miễn phí vận chuyển tiêu chuẩn cho đơn từ 5.000.000đ.",
                DiscountType = PromotionDiscountType.FreeShipping,
                DiscountValue = 0m,
                MinimumOrderAmount = 5000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Miễn phí ship tối đa 50.000đ cho đơn giao tiêu chuẩn.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("f36a2b14-7dc6-42b2-8f55-594bbd3d5c0f"),
                Name = "Tuần lễ GPU - Giảm 2 triệu",
                Code = "GPUFEST",
                Description = "Giảm ngay 2.000.000đ cho đơn hàng có GPU RTX 40 series.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 2000000m,
                MinimumOrderAmount = 15000000m,
                MaxUsage = 300,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 6, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 6, 30, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho danh mục GPU, mỗi khách hàng 1 lần.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("8d3d3dbb-0e05-4ec5-87b0-92cd87272171"),
                Name = "Combo PC Gaming -5%",
                Code = "GAMING5",
                Description = "Giảm 5% cho đơn hàng PC gaming và linh kiện kèm theo.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 5m,
                MinimumOrderAmount = 12000000m,
                MaxUsage = 400,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho đơn hàng PC gaming kèm linh kiện, không cộng dồn mã khác.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("73e4a132-71c1-4cbe-b562-a2dba7d59c5a"),
                Name = "Giảm 100.000đ cho đơn từ 3 triệu",
                Code = "SAVE100K",
                Description = "Giảm trực tiếp 100.000đ cho đơn từ 3.000.000đ.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 100000m,
                MinimumOrderAmount = 3000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho mọi đơn hàng đủ điều kiện.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("3f23f915-a767-4bc2-b96f-4fe3852f4c68"),
                Name = "Giảm 200.000đ cho đơn từ 6 triệu",
                Code = "SAVE200K",
                Description = "Giảm 200.000đ khi hóa đơn đạt 6.000.000đ.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 200000m,
                MinimumOrderAmount = 6000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho tất cả danh mục.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("c1d0e390-431a-4a67-914c-342b3229762a"),
                Name = "Tặng 300.000đ cho đơn màn hình",
                Code = "MONITOR300",
                Description = "Giảm ngay 300.000đ cho các mẫu màn hình cao cấp.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 300000m,
                MinimumOrderAmount = 7000000m,
                MaxUsage = 300,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 6, 30, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho danh mục màn hình.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("ab85ec21-87d5-43dc-9d6a-9f97b5f04363"),
                Name = "Sinh viên giảm 5%",
                Code = "STUDENT5",
                Description = "Giảm 5% cho học sinh sinh viên (tối đa 1.500.000đ).",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 5m,
                MinimumOrderAmount = 4000000m,
                MaxUsage = 400,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 8, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Xuất trình thẻ SV khi nhận hàng.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("df8790ff-93e1-4f74-bac0-1d521fe29065"),
                Name = "Night Owl giảm 3%",
                Code = "NIGHTOWL",
                Description = "Giảm 3% cho đơn đặt từ 20h - 6h sáng (tối đa 700.000đ).",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 3m,
                MinimumOrderAmount = 3000000m,
                MaxUsage = 200,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho đơn hàng đặt từ 20h - 6h sáng.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("34be0b23-38b3-4d60-8f46-dd367ac5f172"),
                Name = "Giảm 7% đơn từ 20 triệu",
                Code = "ORDER20M",
                Description = "Ưu đãi giảm 7% (tối đa 5.000.000đ) cho đơn hàng từ 20 triệu.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 7m,
                MinimumOrderAmount = 20000000m,
                MaxUsage = 300,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho mọi đơn hàng đủ điều kiện.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("c7d74784-15db-425a-acd1-a58a063d576b"),
                Name = "Miễn phí giao nhanh đơn trên 12 triệu",
                Code = "FASTSHIP12",
                Description = "Miễn phí giao nhanh nội thành cho đơn từ 12 triệu.",
                DiscountType = PromotionDiscountType.FreeShipping,
                DiscountValue = 0m,
                MinimumOrderAmount = 12000000m,
                MaxUsage = 200,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 9, 30, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho giao nhanh nội thành TP.HCM.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("4da77d74-3c0e-463a-bd96-846978f3913a"),
                Name = "Tháng săn laptop - 6%",
                Code = "LAPTOP6",
                Description = "Giảm 6% (tối đa 3.000.000đ) cho laptop văn phòng.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 6m,
                MinimumOrderAmount = 15000000m,
                MaxUsage = 350,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 4, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 4, 30, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho danh mục laptop văn phòng.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("d90f82eb-0c3f-4815-90fa-5eaaef818572"),
                Name = "Giảm 400.000đ phụ kiện gaming",
                Code = "GEAR400",
                Description = "Ưu đãi 400.000đ cho đơn phụ kiện gaming từ 5 triệu.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 400000m,
                MinimumOrderAmount = 5000000m,
                MaxUsage = 500,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 5, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 7, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho phụ kiện gaming, mỗi khách hàng 2 lần.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("efb58266-ffd4-45d4-9fd1-0b3b124d7876"),
                Name = "Khách thân thiết - giảm 5%",
                Code = "LOYALTY5",
                Description = "Giảm 5% cho khách đã hoàn tất từ 3 đơn hàng.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 5m,
                MinimumOrderAmount = 4000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng từ đơn hàng thứ 4 trở đi.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null,
                RequiredCompletedOrders = 3
            },
            new Promotion
            {
                PromotionId = Guid.Parse("8985b4f2-4e84-4ad1-b3b1-b01eec979c31"),
                Name = "VIP giảm 500.000đ",
                Code = "VIP500",
                Description = "Khách VIP giảm 500.000đ cho đơn từ 15 triệu.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 500000m,
                MinimumOrderAmount = 15000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho khách đã hoàn tất ít nhất 5 đơn.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null,
                RequiredCompletedOrders = 5
            },
            new Promotion
            {
                PromotionId = Guid.Parse("63a253e7-a5f0-4bfb-8c2f-3f7eb5a1f3e1"),
                Name = "ELITE giảm 1.000.000đ",
                Code = "ELITE1M",
                Description = "Khách ELITE giảm 1.000.000đ cho đơn từ 30 triệu.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 1000000m,
                MinimumOrderAmount = 30000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho khách đã hoàn tất từ 10 đơn trở lên.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null,
                RequiredCompletedOrders = 10
            },
            new Promotion
            {
                PromotionId = Guid.Parse("3d4f13d0-0c75-4a56-bc6a-4b2e8d03de5a"),
                Name = "Workstation pro - giảm 8%",
                Code = "WS8",
                Description = "Giảm 8% (tối đa 6.000.000đ) cho workstation cao cấp.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 8m,
                MinimumOrderAmount = 25000000m,
                MaxUsage = 150,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 5, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho danh mục PC Workstation.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("ceaba282-3a6e-4e58-801e-998c582bde78"),
                Name = "Flash Sale bàn phím -200k",
                Code = "KEYFLASH",
                Description = "Giảm 200.000đ cho bàn phím cơ từ 2.500.000đ.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 200000m,
                MinimumOrderAmount = 2500000m,
                MaxUsage = 500,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 5, 5, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 5, 20, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho danh mục phụ kiện bàn phím.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("f4b7f575-04c3-45c5-8201-0e61fd1d244d"),
                Name = "Summer Tech - giảm 4%",
                Code = "SUMMER4",
                Description = "Giảm 4% (tối đa 1.200.000đ) cho mọi đơn hè 2025.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 4m,
                MinimumOrderAmount = 5000000m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 6, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 8, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho mọi đơn đủ điều kiện.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("6d1189e3-3cf1-4e8b-95ea-1fb923b1696b"),
                Name = "Miễn phí ship khách trung thành",
                Code = "LOYALSHIP",
                Description = "Miễn phí vận chuyển cho khách đã hoàn tất 5 đơn.",
                DiscountType = PromotionDiscountType.FreeShipping,
                DiscountValue = 0m,
                MinimumOrderAmount = 0m,
                MaxUsage = null,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho khách đã hoàn thành ít nhất 5 đơn.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null,
                RequiredCompletedOrders = 5
            },
            new Promotion
            {
                PromotionId = Guid.Parse("7b5a55a6-4c8f-4d59-a6d5-50f65d2a10a1"),
                Name = "Ultra Monitor giảm 8%",
                Code = "ULTRAMON8",
                Description = "Giảm 8% (tối đa 2.000.000đ) khi mua màn hình UltraGear/UltraSharp.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 8m,
                MinimumOrderAmount = 15000000m,
                MaxUsage = 200,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 7, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 9, 30, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho các dòng màn hình cao cấp.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("a9c0d5ba-0520-4e85-97eb-6dc312d747d9"),
                Name = "Giảm 150.000đ phụ kiện văn phòng",
                Code = "WORK150",
                Description = "Giảm 150.000đ cho phụ kiện Logitech/Microsoft từ 2 triệu.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 150000m,
                MinimumOrderAmount = 2000000m,
                MaxUsage = 500,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 8, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 10, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho phụ kiện văn phòng thương hiệu Logitech/Microsoft.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("e9ad1c0c-9295-4a3a-9b7b-147026a4f702"),
                Name = "Back to School giảm 500.000đ",
                Code = "BTS500",
                Description = "Giảm ngay 500.000đ cho combo laptop + balo + chuột.",
                DiscountType = PromotionDiscountType.FixedAmount,
                DiscountValue = 500000m,
                MinimumOrderAmount = 12000000m,
                MaxUsage = 400,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 8, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 9, 30, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho combo laptop đi học.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            },
            new Promotion
            {
                PromotionId = Guid.Parse("f1ac3ec3-8663-4c94-a176-69ac19cf31f2"),
                Name = "Year End Sale - 9%",
                Code = "YEAR9",
                Description = "Giảm 9% (tối đa 4.500.000đ) cho đơn cuối năm từ 25 triệu.",
                DiscountType = PromotionDiscountType.Percentage,
                DiscountValue = 9m,
                MinimumOrderAmount = 25000000m,
                MaxUsage = 500,
                UsageCount = 0,
                StartDate = new DateTimeOffset(2025, 11, 1, 0, 0, 0, TimeSpan.Zero),
                EndDate = new DateTimeOffset(2025, 12, 31, 23, 59, 59, TimeSpan.Zero),
                IsActive = true,
                Conditions = "Áp dụng cho chương trình cuối năm.",
                CreatedAt = createdAt,
                CreatedBy = systemUserId,
                IsDeleted = false,
                DeletedAt = null,
                DeletedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }
        };
        builder.Entity<Promotion>().HasData(promotions);
    }
}

