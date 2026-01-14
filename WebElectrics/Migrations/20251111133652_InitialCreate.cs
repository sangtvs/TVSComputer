using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebElectrics.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    BrandId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoPath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.BrandId);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsVisible = table.Column<bool>(type: "bit", nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    MetaTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MetaKeywords = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                    table.ForeignKey(
                        name: "FK_Categories_Categories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Promotions",
                columns: table => new
                {
                    PromotionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DiscountType = table.Column<int>(type: "int", nullable: false),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinimumOrderAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxUsage = table.Column<int>(type: "int", nullable: true),
                    UsageCount = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EndDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Conditions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsForFirstPurchase = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    RequiredCompletedOrders = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotions", x => x.PromotionId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DefaultShippingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LastLoginAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EmailConfirmedManually = table.Column<bool>(type: "bit", nullable: false),
                    FailedLoginCount = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PriceOriginal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PriceSell = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    AvailabilityStatus = table.Column<int>(type: "int", nullable: false),
                    StockQty = table.Column<int>(type: "int", nullable: false),
                    LowStockThreshold = table.Column<int>(type: "int", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BrandId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShippingWeight = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: true),
                    SeoMetaTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeoMetaDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeoKeywords = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AverageRating = table.Column<double>(type: "float", nullable: false),
                    TotalReviews = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "BrandId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaims_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    CartId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CartKey = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.CartId);
                    table.ForeignKey(
                        name: "FK_Carts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LoginHistories",
                columns: table => new
                {
                    LoginHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DeviceInfo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsSuccessful = table.Column<bool>(type: "bit", nullable: false),
                    LoggedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginHistories", x => x.LoginHistoryId);
                    table.ForeignKey(
                        name: "FK_LoginHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ShippingFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ShippingName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ShippingPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ShippingEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ShippingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ShippingProvince = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippingDistrict = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippingWard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInvoiceSent = table.Column<bool>(type: "bit", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PasswordHistories",
                columns: table => new
                {
                    PasswordHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ChangedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordHistories", x => x.PasswordHistoryId);
                    table.ForeignKey(
                        name: "FK_PasswordHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PasswordResetTokens",
                columns: table => new
                {
                    PasswordResetTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordResetTokens", x => x.PasswordResetTokenId);
                    table.ForeignKey(
                        name: "FK_PasswordResetTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PromotionRedemptions",
                columns: table => new
                {
                    PromotionRedemptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PromotionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsageCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionRedemptions", x => x.PromotionRedemptionId);
                    table.ForeignKey(
                        name: "FK_PromotionRedemptions_Promotions_PromotionId",
                        column: x => x.PromotionId,
                        principalTable: "Promotions",
                        principalColumn: "PromotionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromotionRedemptions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserActivities",
                columns: table => new
                {
                    UserActivityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MetadataJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivities", x => x.UserActivityId);
                    table.ForeignKey(
                        name: "FK_UserActivities_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaims_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogins_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    ProductImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    AltText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImages", x => x.ProductImageId);
                    table.ForeignKey(
                        name: "FK_ProductImages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSpecifications",
                columns: table => new
                {
                    ProductSpecificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSpecifications", x => x.ProductSpecificationId);
                    table.ForeignKey(
                        name: "FK_ProductSpecifications_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    CartItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CartId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProductSku = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ProductThumbnail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderStatusHistories",
                columns: table => new
                {
                    OrderStatusHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStatus = table.Column<int>(type: "int", nullable: false),
                    ToStatus = table.Column<int>(type: "int", nullable: false),
                    ChangedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderStatusHistories", x => x.OrderStatusHistoryId);
                    table.ForeignKey(
                        name: "FK_OrderStatusHistories_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderSupportTickets",
                columns: table => new
                {
                    OrderSupportTicketId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrderNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TicketType = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Response = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderSupportTickets", x => x.OrderSupportTicketId);
                    table.ForeignKey(
                        name: "FK_OrderSupportTickets_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderSupportTickets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Method = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TransactionCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProviderResponse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaidAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.PaymentId);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    ReviewId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(2,1)", precision: 2, scale: 1, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsVerifiedPurchase = table.Column<bool>(type: "bit", nullable: false),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HelpfulCount = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.ReviewId);
                    table.ForeignKey(
                        name: "FK_Reviews_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReviewImages",
                columns: table => new
                {
                    ReviewImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewImages", x => x.ReviewImageId);
                    table.ForeignKey(
                        name: "FK_ReviewImages_Reviews_ReviewId",
                        column: x => x.ReviewId,
                        principalTable: "Reviews",
                        principalColumn: "ReviewId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "BrandId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "DisplayOrder", "IsDeleted", "IsVisible", "LogoPath", "Name", "Slug", "UpdatedAt", "UpdatedBy", "Website" },
                values: new object[,]
                {
                    { new Guid("0d0abdea-0d2e-4e17-8c9f-1c2df8a75fcb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/intel.png", "Intel", "intel", null, null, null },
                    { new Guid("1c2cf6d0-687d-4f1a-9f55-64fdf0d6c2f9"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/msi.png", "MSI", "msi", null, null, null },
                    { new Guid("46d9a0d0-9d7f-4fda-96d7-21f0ad2bff1a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/hp.png", "HP", "hp", null, null, null },
                    { new Guid("5b78466c-f989-4f63-b8f4-2b4e5e4f9d11"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/logitech.png", "Logitech", "logitech", null, null, null },
                    { new Guid("6b859504-517a-4e58-8d7b-cac8c7a90bf1"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/lg.png", "LG", "lg", null, null, null },
                    { new Guid("6d6ee87b-2a76-4e4a-8f4f-6d0b8b5bd4a1"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/dell.png", "Dell", "dell", null, null, null },
                    { new Guid("9a2f5d42-7f32-42fb-9d34-1b098fae3ee5"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/asus.png", "Asus", "asus", null, null, null },
                    { new Guid("a5f1d1b8-8448-4c66-8432-f7f1c1d7f91d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/acer.png", "Acer", "acer", null, null, null },
                    { new Guid("aab93a9e-6d7a-44b2-9ffb-4a1fb26a40cc"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/western-digital.png", "Western Digital", "western-digital", null, null, null },
                    { new Guid("b2f18445-0a15-45ad-a41c-8d4782551d2e"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/amd.png", "AMD", "amd", null, null, null },
                    { new Guid("b9e7af03-3a0e-45d4-8051-d63dff5f8e0d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/corsair.png", "Corsair", "corsair", null, null, null },
                    { new Guid("c1f6418f-6cc6-4d62-b571-1a632d0105d7"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/samsung.png", "Samsung", "samsung", null, null, null },
                    { new Guid("c79d08ad-4a6e-4a6a-9c68-537454b6ca96"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/lenovo.png", "Lenovo", "lenovo", null, null, null },
                    { new Guid("f2f76345-61bb-4f10-9a2f-18f0b449dd57"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/gigabyte.png", "Gigabyte", "gigabyte", null, null, null },
                    { new Guid("fe0c7d84-7ae6-4f0f-81c5-db01a5e12ce0"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 0, false, true, "/uploads/brands/nvidia.png", "NVIDIA", "nvidia", null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "DisplayOrder", "Icon", "ImagePath", "IsDeleted", "IsVisible", "MetaDescription", "MetaKeywords", "MetaTitle", "Name", "ParentId", "Slug", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("0f9897e8-7b68-4cf3-8e4f-4f6881f2bc11"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 8, null, "/uploads/categories/ssd.jpg", false, true, null, null, null, "SSD", null, "ssd", null, null },
                    { new Guid("1c16bb21-9306-494c-9a38-4484a1c2cc74"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 6, null, "/uploads/categories/gpu.jpg", false, true, null, null, null, "GPU", null, "gpu", null, null },
                    { new Guid("3e94528d-5f76-4b58-ae9b-56a0f6cecc1a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 4, null, "/uploads/categories/pc-gaming.jpg", false, true, null, null, null, "PC Gaming", null, "pc-gaming", null, null },
                    { new Guid("6b3ee137-9a8f-4d75-a853-3b091696e4d4"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 2, null, "/uploads/categories/laptop-gaming.jpg", false, true, null, null, null, "Laptop Gaming", null, "laptop-gaming", null, null },
                    { new Guid("9c96f2fc-cd5a-4edd-8f4e-0ce460a90d1f"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 7, null, "/uploads/categories/ram.jpg", false, true, null, null, null, "RAM", null, "ram", null, null },
                    { new Guid("a17af5a1-5d9a-4d28-b66f-96455ce49963"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 9, null, "/uploads/categories/monitor.jpg", false, true, null, null, null, "Màn hình", null, "monitor", null, null },
                    { new Guid("a2d25d89-6af3-4c81-9960-b99ef54cfa43"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 3, null, "/uploads/categories/pc-workstation.jpg", false, true, null, null, null, "PC Workstation", null, "pc-workstation", null, null },
                    { new Guid("a8893b0d-44f0-40a3-9c87-285bc2ae2adb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 10, null, "/uploads/categories/peripheral.jpg", false, true, null, null, null, "Phụ kiện", null, "peripheral", null, null },
                    { new Guid("c4e9ad7b-abe3-46a5-8a8d-28de0f4d9c83"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 5, null, "/uploads/categories/cpu.jpg", false, true, null, null, null, "CPU", null, "cpu", null, null },
                    { new Guid("f2be4427-7bda-4ab5-9f40-3d74a53ce38d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, null, 1, null, "/uploads/categories/laptop-ultrabook.jpg", false, true, null, null, null, "Laptop Ultrabook", null, "laptop-ultrabook", null, null }
                });

            migrationBuilder.InsertData(
                table: "Promotions",
                columns: new[] { "PromotionId", "Code", "Conditions", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "DiscountType", "DiscountValue", "EndDate", "IsActive", "IsDeleted", "IsForFirstPurchase", "MaxUsage", "MinimumOrderAmount", "Name", "RequiredCompletedOrders", "StartDate", "UpdatedAt", "UpdatedBy", "UsageCount" },
                values: new object[] { new Guid("1b6a66f7-ec45-4a91-ba24-5be1e5f96365"), "WELCOME10", "Chỉ áp dụng cho đơn hàng đầu tiên, không áp dụng cùng chương trình khác.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 10% tối đa 3.000.000đ cho đơn hàng đầu tiên.", 1, 10m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, true, 1000, 5000000m, "Chào khách hàng mới", null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 });

            migrationBuilder.InsertData(
                table: "Promotions",
                columns: new[] { "PromotionId", "Code", "Conditions", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "DiscountType", "DiscountValue", "EndDate", "IsActive", "IsDeleted", "MaxUsage", "MinimumOrderAmount", "Name", "RequiredCompletedOrders", "StartDate", "UpdatedAt", "UpdatedBy", "UsageCount" },
                values: new object[,]
                {
                    { new Guid("34be0b23-38b3-4d60-8f46-dd367ac5f172"), "ORDER20M", "Áp dụng cho mọi đơn hàng đủ điều kiện.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Ưu đãi giảm 7% (tối đa 5.000.000đ) cho đơn hàng từ 20 triệu.", 1, 7m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 300, 20000000m, "Giảm 7% đơn từ 20 triệu", null, new DateTimeOffset(new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("3d4f13d0-0c75-4a56-bc6a-4b2e8d03de5a"), "WS8", "Áp dụng cho danh mục PC Workstation.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 8% (tối đa 6.000.000đ) cho workstation cao cấp.", 1, 8m, new DateTimeOffset(new DateTime(2025, 5, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 150, 25000000m, "Workstation pro - giảm 8%", null, new DateTimeOffset(new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("3f23f915-a767-4bc2-b96f-4fe3852f4c68"), "SAVE200K", "Áp dụng cho tất cả danh mục.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 200.000đ khi hóa đơn đạt 6.000.000đ.", 2, 200000m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 6000000m, "Giảm 200.000đ cho đơn từ 6 triệu", null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("4da77d74-3c0e-463a-bd96-846978f3913a"), "LAPTOP6", "Áp dụng cho danh mục laptop văn phòng.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 6% (tối đa 3.000.000đ) cho laptop văn phòng.", 1, 6m, new DateTimeOffset(new DateTime(2025, 4, 30, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 350, 15000000m, "Tháng săn laptop - 6%", null, new DateTimeOffset(new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("63a253e7-a5f0-4bfb-8c2f-3f7eb5a1f3e1"), "ELITE1M", "Áp dụng cho khách đã hoàn tất từ 10 đơn trở lên.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Khách ELITE giảm 1.000.000đ cho đơn từ 30 triệu.", 2, 1000000m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 30000000m, "ELITE giảm 1.000.000đ", 10, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("6d1189e3-3cf1-4e8b-95ea-1fb923b1696b"), "LOYALSHIP", "Áp dụng cho khách đã hoàn thành ít nhất 5 đơn.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Miễn phí vận chuyển cho khách đã hoàn tất 5 đơn.", 3, 0m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 0m, "Miễn phí ship khách trung thành", 5, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("73e4a132-71c1-4cbe-b562-a2dba7d59c5a"), "SAVE100K", "Áp dụng cho mọi đơn hàng đủ điều kiện.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm trực tiếp 100.000đ cho đơn từ 3.000.000đ.", 2, 100000m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 3000000m, "Giảm 100.000đ cho đơn từ 3 triệu", null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("7b5a55a6-4c8f-4d59-a6d5-50f65d2a10a1"), "ULTRAMON8", "Áp dụng cho các dòng màn hình cao cấp.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 8% (tối đa 2.000.000đ) khi mua màn hình UltraGear/UltraSharp.", 1, 8m, new DateTimeOffset(new DateTime(2025, 9, 30, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 200, 15000000m, "Ultra Monitor giảm 8%", null, new DateTimeOffset(new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("8985b4f2-4e84-4ad1-b3b1-b01eec979c31"), "VIP500", "Áp dụng cho khách đã hoàn tất ít nhất 5 đơn.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Khách VIP giảm 500.000đ cho đơn từ 15 triệu.", 2, 500000m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 15000000m, "VIP giảm 500.000đ", 5, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("8d3d3dbb-0e05-4ec5-87b0-92cd87272171"), "GAMING5", "Áp dụng cho đơn hàng PC gaming kèm linh kiện, không cộng dồn mã khác.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 5% cho đơn hàng PC gaming và linh kiện kèm theo.", 1, 5m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 400, 12000000m, "Combo PC Gaming -5%", null, new DateTimeOffset(new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("a9c0d5ba-0520-4e85-97eb-6dc312d747d9"), "WORK150", "Áp dụng cho phụ kiện văn phòng thương hiệu Logitech/Microsoft.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 150.000đ cho phụ kiện Logitech/Microsoft từ 2 triệu.", 2, 150000m, new DateTimeOffset(new DateTime(2025, 10, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 500, 2000000m, "Giảm 150.000đ phụ kiện văn phòng", null, new DateTimeOffset(new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("ab85ec21-87d5-43dc-9d6a-9f97b5f04363"), "STUDENT5", "Xuất trình thẻ SV khi nhận hàng.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 5% cho học sinh sinh viên (tối đa 1.500.000đ).", 1, 5m, new DateTimeOffset(new DateTime(2025, 8, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 400, 4000000m, "Sinh viên giảm 5%", null, new DateTimeOffset(new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("c1d0e390-431a-4a67-914c-342b3229762a"), "MONITOR300", "Áp dụng cho danh mục màn hình.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm ngay 300.000đ cho các mẫu màn hình cao cấp.", 2, 300000m, new DateTimeOffset(new DateTime(2025, 6, 30, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 300, 7000000m, "Tặng 300.000đ cho đơn màn hình", null, new DateTimeOffset(new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("c7d74784-15db-425a-acd1-a58a063d576b"), "FASTSHIP12", "Áp dụng cho giao nhanh nội thành TP.HCM.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Miễn phí giao nhanh nội thành cho đơn từ 12 triệu.", 3, 0m, new DateTimeOffset(new DateTime(2025, 9, 30, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 200, 12000000m, "Miễn phí giao nhanh đơn trên 12 triệu", null, new DateTimeOffset(new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("ceaba282-3a6e-4e58-801e-998c582bde78"), "KEYFLASH", "Áp dụng cho danh mục phụ kiện bàn phím.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 200.000đ cho bàn phím cơ từ 2.500.000đ.", 2, 200000m, new DateTimeOffset(new DateTime(2025, 5, 20, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 500, 2500000m, "Flash Sale bàn phím -200k", null, new DateTimeOffset(new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("d90f82eb-0c3f-4815-90fa-5eaaef818572"), "GEAR400", "Áp dụng cho phụ kiện gaming, mỗi khách hàng 2 lần.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Ưu đãi 400.000đ cho đơn phụ kiện gaming từ 5 triệu.", 2, 400000m, new DateTimeOffset(new DateTime(2025, 7, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 500, 5000000m, "Giảm 400.000đ phụ kiện gaming", null, new DateTimeOffset(new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("df8790ff-93e1-4f74-bac0-1d521fe29065"), "NIGHTOWL", "Áp dụng cho đơn hàng đặt từ 20h - 6h sáng.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 3% cho đơn đặt từ 20h - 6h sáng (tối đa 700.000đ).", 1, 3m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 200, 3000000m, "Night Owl giảm 3%", null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("e9ad1c0c-9295-4a3a-9b7b-147026a4f702"), "BTS500", "Áp dụng cho combo laptop đi học.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm ngay 500.000đ cho combo laptop + balo + chuột.", 2, 500000m, new DateTimeOffset(new DateTime(2025, 9, 30, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 400, 12000000m, "Back to School giảm 500.000đ", null, new DateTimeOffset(new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("eca0a6b3-5d7b-4d8a-9ef7-2f31f4a5c929"), "FREESHIP50", "Miễn phí ship tối đa 50.000đ cho đơn giao tiêu chuẩn.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Miễn phí vận chuyển tiêu chuẩn cho đơn từ 5.000.000đ.", 3, 0m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 5000000m, "Miễn phí vận chuyển đơn từ 5 triệu", null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("efb58266-ffd4-45d4-9fd1-0b3b124d7876"), "LOYALTY5", "Áp dụng từ đơn hàng thứ 4 trở đi.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 5% cho khách đã hoàn tất từ 3 đơn hàng.", 1, 5m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 4000000m, "Khách thân thiết - giảm 5%", 3, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("f1ac3ec3-8663-4c94-a176-69ac19cf31f2"), "YEAR9", "Áp dụng cho chương trình cuối năm.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 9% (tối đa 4.500.000đ) cho đơn cuối năm từ 25 triệu.", 1, 9m, new DateTimeOffset(new DateTime(2025, 12, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 500, 25000000m, "Year End Sale - 9%", null, new DateTimeOffset(new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("f36a2b14-7dc6-42b2-8f55-594bbd3d5c0f"), "GPUFEST", "Áp dụng cho danh mục GPU, mỗi khách hàng 1 lần.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm ngay 2.000.000đ cho đơn hàng có GPU RTX 40 series.", 2, 2000000m, new DateTimeOffset(new DateTime(2025, 6, 30, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, 300, 15000000m, "Tuần lễ GPU - Giảm 2 triệu", null, new DateTimeOffset(new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 },
                    { new Guid("f4b7f575-04c3-45c5-8201-0e61fd1d244d"), "SUMMER4", "Áp dụng cho mọi đơn đủ điều kiện.", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Giảm 4% (tối đa 1.200.000đ) cho mọi đơn hè 2025.", 1, 4m, new DateTimeOffset(new DateTime(2025, 8, 31, 23, 59, 59, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, false, null, 5000000m, "Summer Tech - giảm 4%", null, new DateTimeOffset(new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "Description", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("3c9c8d90-5a8a-4b9a-9d86-f74cf42f3d02"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Quản trị viên hệ thống", "Admin", "ADMIN" },
                    { new Guid("c54b56c2-5a50-4c76-aec7-5f9daf7afdf5"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khách hàng", "Customer", "CUSTOMER" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AccessFailedCount", "Address", "AvatarUrl", "ConcurrencyStamp", "CreatedAt", "DefaultShippingAddress", "Email", "EmailConfirmed", "EmailConfirmedManually", "FailedLoginCount", "FullName", "IsActive", "LastLoginAt", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UpdatedAt", "UserName" },
                values: new object[] { new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), 0, "123 Trần Hưng Đạo, Quận 1, TP. Hồ Chí Minh", null, "d2194ade-4a9a-437c-a66e-108b0c23e80a", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, "admin@tvscomputer.com", true, false, 0, "TVS Computer Admin", true, null, false, null, "ADMIN@TVSCOMPUTER.COM", "ADMIN@TVSCOMPUTER.COM", "AQAAAAIAAYagAAAAEH6bnva24SPn3FA3epI/crYOY36YVVE0slk7yiURvhaR/M44mUbKfqiO+SsxJn/c3g==", "0900000000", false, "333aa50f-f08e-46b0-820a-96aaaf89d768", false, null, "admin@tvscomputer.com" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "AvailabilityStatus", "AverageRating", "Barcode", "BrandId", "CategoryId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "DiscountPercent", "IsDeleted", "LowStockThreshold", "Name", "PriceOriginal", "PriceSell", "SeoKeywords", "SeoMetaDescription", "SeoMetaTitle", "ShippingWeight", "ShortDescription", "Sku", "Slug", "StockQty", "TotalReviews", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), 0, 0.0, null, new Guid("9a2f5d42-7f32-42fb-9d34-1b098fae3ee5"), new Guid("6b3ee137-9a8f-4d75-a853-3b091696e4d4"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "ROG Strix G16 trang bị Intel Core i9-14900HX, RTX 4070 8GB, RAM 32GB, SSD 1TB, hệ thống tản nhiệt Tri-Fan mát mẻ.", 11.1m, false, 4, "ASUS ROG Strix G16 (2024)", 44990000m, 39990000m, "ASUS,ROG Strix,G16,RTX 4070", "Laptop gaming ASUS ROG Strix G16 2024 với RTX 4070, màn 240Hz, mua tại TVS Computer.", "ROG Strix G16 RTX 4070 chính hãng", 2.3m, "Laptop gaming ROG Strix G16 - RTX 4070, màn 240Hz, tản nhiệt buồng hơi.", "AS-ROG-G16-2024", "asus-rog-strix-g16-2024", 12, 0, null, null },
                    { new Guid("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), 0, 0.0, null, new Guid("9a2f5d42-7f32-42fb-9d34-1b098fae3ee5"), new Guid("1c16bb21-9306-494c-9a38-4484a1c2cc74"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "ASUS TUF Gaming RTX 4070 Ti OC 12GB GDDR6X, xung boost 2730MHz, tấm backplate kim loại, 3 quạt Axial-Tech.", 6.1m, false, 6, "ASUS TUF Gaming RTX 4070 Ti OC", 32990000m, 30990000m, "ASUS,TUF,RTX 4070 Ti,GPU", "Card đồ họa ASUS TUF RTX 4070 Ti OC chính hãng tại TVS Computer.", "ASUS TUF Gaming RTX 4070 Ti OC", 1.8m, "Card đồ họa ASUS TUF RTX 4070 Ti OC với hệ thống tản Axial-Tech.", "AS-RTX4070TI-TUF", "asus-tuf-gaming-rtx-4070-ti-oc", 18, 0, null, null },
                    { new Guid("13f5ff76-8751-4f24-b336-900d43a7f2af"), 0, 0.0, null, new Guid("fe0c7d84-7ae6-4f0f-81c5-db01a5e12ce0"), new Guid("3e94528d-5f76-4b58-ae9b-56a0f6cecc1a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Cấu hình: Ryzen 9 7950X3D, RTX 4090 24GB, RAM 64GB DDR5, SSD 2TB, PSU 1200W, tản nước custom Lian Li.", 7.6m, false, 3, "TVS Cyber Raptor Gaming PC", 52990000m, 48990000m, "PC gaming,RTX 4090,Ryzen 9", "Dàn PC gaming cao cấp với RTX 4090, Ryzen 9 tại TVS Computer.", "PC gaming RTX 4090 Cyber Raptor", 14.0m, "PC gaming RTX 4090, Ryzen 9, tản nước custom RGB.", "TVS-GAME-RAPTOR", "tvs-cyber-raptor-gaming-pc", 9, 0, null, null },
                    { new Guid("403f2d30-3e21-4652-86b8-409775d390d4"), 0, 0.0, null, new Guid("6d6ee87b-2a76-4e4a-8f4f-6d0b8b5bd4a1"), new Guid("a17af5a1-5d9a-4d28-b66f-96455ce49963"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Dell U2723QE 27\", 4K, hỗ trợ USB-C 90W Power Delivery, Hub RJ45, màu sắc chuẩn Delta E < 2.", 12.5m, false, 4, "Dell UltraSharp U2723QE 4K USB-C Hub", 23990000m, 20990000m, "Dell,UltraSharp,U2723QE,Monitor", "Màn hình văn phòng cao cấp Dell UltraSharp U2723QE USB-C Hub tại TVS Computer.", "Dell UltraSharp U2723QE 4K", 6.0m, "Màn hình Dell UltraSharp U2723QE IPS Black 4K tích hợp USB-C Hub.", "DE-U2723QE", "dell-ultrasharp-u2723qe", 14, 0, null, null },
                    { new Guid("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), 0, 0.0, null, new Guid("b9e7af03-3a0e-45d4-8051-d63dff5f8e0d"), new Guid("9c96f2fc-cd5a-4edd-8f4e-0ce460a90d1f"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Corsair Vengeance RGB DDR5 với IC chọn lọc, hỗ trợ Intel XMP 3.0, tản nhiệt nhôm và iCUE RGB.", 11.1m, false, 12, "Corsair Vengeance RGB DDR5 32GB (2x16GB) 6000MHz", 4499000m, 3999000m, "Corsair,Vengeance,DDR5,RAM", "RAM Corsair Vengeance RGB DDR5 32GB bus 6000MHz chính hãng tại TVS Computer.", "Corsair Vengeance RGB DDR5 32GB 6000MHz", 0.4m, "Kit RAM Corsair Vengeance RGB DDR5 32GB bus 6000MHz.", "COR-DDR5-32GB-6000", "corsair-vengeance-rgb-ddr5-32gb-6000", 50, 0, null, null },
                    { new Guid("5c01d1df-a436-46ee-bfa9-5b739d53295d"), 0, 0.0, null, new Guid("f2f76345-61bb-4f10-9a2f-18f0b449dd57"), new Guid("6b3ee137-9a8f-4d75-a853-3b091696e4d4"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Gigabyte AORUS 15X trang bị Intel Core i9-13900HX, RTX 4080, RAM 32GB, SSD 1TB.", 8.7m, false, 3, "Gigabyte AORUS 15X", 45990000m, 41990000m, "Gigabyte,AORUS 15X,RTX 4080", "Laptop gaming Gigabyte AORUS 15X hiệu năng cao tại TVS Computer.", "Gigabyte AORUS 15X RTX 4080", 2.6m, "AORUS 15X với màn 165Hz, RTX 4080 và hệ thống tản WINDFORCE Infinity.", "GB-AORUS-15X", "gigabyte-aorus-15x", 10, 0, null, null },
                    { new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), 0, 0.0, null, new Guid("1c2cf6d0-687d-4f1a-9f55-64fdf0d6c2f9"), new Guid("6b3ee137-9a8f-4d75-a853-3b091696e4d4"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Raider GE78 HX sở hữu Intel Core i9-14900HX, RTX 4080 12GB, RAM 32GB và màn IPS 17\" 240Hz.", 7.0m, false, 3, "MSI Raider GE78 HX", 56990000m, 52990000m, "MSI,Raider,GE78,RTX 4080", "Laptop gaming MSI Raider GE78 HX cao cấp, mua tại TVS Computer.", "MSI Raider GE78 HX RTX 4080", 2.9m, "MSI Raider GE78 HX với dải RGB Mystic Light, hiệu năng đỉnh cao.", "MS-GE78-HX", "msi-raider-ge78-hx", 8, 0, null, null },
                    { new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), 0, 0.0, null, new Guid("5b78466c-f989-4f63-b8f4-2b4e5e4f9d11"), new Guid("a8893b0d-44f0-40a3-9c87-285bc2ae2adb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "MX Master 3S hỗ trợ MagSpeed, kết nối Bluetooth/Logi Bolt, pin 70 ngày, thích hợp cho dân văn phòng & thiết kế.", 10.0m, false, 20, "Logitech MX Master 3S", 2999000m, 2699000m, "Logitech,MX Master 3S,Chuột không dây", "Chuột không dây Logitech MX Master 3S cảm biến 8K DPI tại TVS Computer.", "Logitech MX Master 3S chính hãng", 0.35m, "Chuột không dây Logitech MX Master 3S với cảm biến 8K DPI.", "LOGI-MX-3S", "logitech-mx-master-3s", 80, 0, null, null },
                    { new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), 0, 0.0, null, new Guid("6b859504-517a-4e58-8d7b-cac8c7a90bf1"), new Guid("a17af5a1-5d9a-4d28-b66f-96455ce49963"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "LG UltraGear 27GP950 hỗ trợ HDMI 2.1, G-Sync Compatible, HDR600, phù hợp chơi console & PC.", 12.0m, false, 4, "LG UltraGear 27GP950 4K 144Hz", 24990000m, 21990000m, "LG,UltraGear,27GP950,Monitor", "Màn hình gaming LG UltraGear 27GP950 4K Nano IPS tại TVS Computer.", "LG UltraGear 27GP950 4K 144Hz", 5.1m, "Màn hình gaming LG UltraGear 27GP950 4K Nano IPS 144Hz.", "LG-27GP950", "lg-ultragear-27gp950-4k", 16, 0, null, null },
                    { new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), 0, 0.0, null, new Guid("0d0abdea-0d2e-4e17-8c9f-1c2df8a75fcb"), new Guid("c4e9ad7b-abe3-46a5-8a8d-28de0f4d9c83"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Intel Core i9-14900K với 24 nhân 32 luồng, hỗ trợ DDR5, PCIe 5.0, phù hợp gaming & creator.", 5.9m, false, 10, "Intel Core i9-14900K", 16990000m, 15990000m, "Intel,Core i9,14900K,CPU", "CPU Intel Core i9-14900K chính hãng, hiệu năng đỉnh cao tại TVS Computer.", "CPU Intel Core i9-14900K", 0.5m, "CPU Intel Core i9-14900K 24 nhân, xung boost 6.0GHz.", "INT-I9-14900K", "intel-core-i9-14900k", 40, 0, null, null },
                    { new Guid("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), 0, 0.0, null, new Guid("9a2f5d42-7f32-42fb-9d34-1b098fae3ee5"), new Guid("f2be4427-7bda-4ab5-9f40-3d74a53ce38d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "ASUS ZenBook 14 OLED UX3402 với Intel Core i7-1360P, RAM 16GB, SSD 512GB và ASUS NumberPad 2.0 tiện lợi.", 13.3m, false, 8, "ASUS ZenBook 14 OLED (UX3402)", 29990000m, 25990000m, "ASUS,ZenBook,OLED", "Trải nghiệm màn hình OLED tuyệt đẹp cùng ZenBook 14 tại TVS Computer.", "ASUS ZenBook 14 OLED 2024", 1.35m, "ZenBook 14 OLED viền siêu mỏng, màn 2.8K 90Hz tuyệt đẹp.", "AS-ZB14-OLED", "asus-zenbook-14-oled-ux3402", 25, 0, null, null },
                    { new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), 0, 0.0, null, new Guid("fe0c7d84-7ae6-4f0f-81c5-db01a5e12ce0"), new Guid("1c16bb21-9306-494c-9a38-4484a1c2cc74"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "NVIDIA GeForce RTX 4090 Founders Edition với kiến trúc Ada Lovelace, 16384 CUDA cores, DLSS 3, hỗ trợ 4 màn hình 8K.", 1.6m, false, 4, "NVIDIA GeForce RTX 4090 Founders Edition", 62990000m, 61990000m, "NVIDIA,RTX 4090,Founders Edition,GPU", "Card đồ họa RTX 4090 FE chính hãng, hiệu năng đồ họa đỉnh cao tại TVS Computer.", "NVIDIA GeForce RTX 4090 Founders Edition", 2.3m, "Card đồ họa RTX 4090 FE 24GB GDDR6X – hiệu năng đỉnh cao 4K/8K.", "NV-RTX4090-FE", "nvidia-geforce-rtx-4090-founders", 12, 0, null, null },
                    { new Guid("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), 0, 0.0, null, new Guid("a5f1d1b8-8448-4c66-8432-f7f1c1d7f91d"), new Guid("6b3ee137-9a8f-4d75-a853-3b091696e4d4"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Acer Predator Helios 16 có Intel Core i9-13900HX, RTX 4080, RAM 32GB, SSD 1TB và hệ thống tản FrostBlade.", 11.6m, false, 4, "Acer Predator Helios 16", 42990000m, 37990000m, "Acer,Predator,Helios 16,RTX 4080", "Laptop gaming Predator Helios 16 màn Mini LED tại TVS Computer.", "Acer Predator Helios 16 RTX 4080", 2.5m, "Predator Helios 16 - RTX 4080, màn Mini LED 250Hz cực sắc.", "AC-HEL16-4080", "acer-predator-helios-16", 14, 0, null, null },
                    { new Guid("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), 0, 0.0, null, new Guid("1c2cf6d0-687d-4f1a-9f55-64fdf0d6c2f9"), new Guid("a2d25d89-6af3-4c81-9960-b99ef54cfa43"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Bộ PC workstation tùy chỉnh Z790: Core i9-14900K, RTX 4080 Super, RAM 64GB DDR5, SSD 2TB + HDD 4TB, nguồn 1000W Platinum.", 7.7m, false, 2, "TVS Creator Pro Z790 Workstation", 64990000m, 59990000m, "Workstation,Render,RTX 4080 Super", "PC workstation dựng phim, render 3D với RTX 4080 Super tại TVS Computer.", "Workstation Creator Pro Z790", 12.5m, "Workstation dựng hình 4K với RTX 4080 Super và CPU Intel Core i9.", "TVS-WS-Z790", "tvs-creator-pro-z790", 6, 0, null, null },
                    { new Guid("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), 0, 0.0, null, new Guid("aab93a9e-6d7a-44b2-9ffb-4a1fb26a40cc"), new Guid("0f9897e8-7b68-4cf3-8e4f-4f6881f2bc11"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "WD Black SN850X đạt tốc độ đọc 7300MB/s, đi kèm Dashboard kiểm soát nhiệt độ, tương thích PS5.", 10.0m, false, 12, "WD Black SN850X 2TB NVMe PCIe 4.0", 6999000m, 6299000m, "Western Digital,WD Black,SN850X,SSD", "SSD WD Black SN850X 2TB chính hãng, hiệu năng tối đa tại TVS Computer.", "WD Black SN850X 2TB NVMe", 0.2m, "SSD WD Black SN850X 2TB dành cho game thủ chuyên nghiệp.", "WD-SN850X-2TB", "wd-black-sn850x-2tb", 45, 0, null, null },
                    { new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), 0, 0.0, null, new Guid("46d9a0d0-9d7f-4fda-96d7-21f0ad2bff1a"), new Guid("f2be4427-7bda-4ab5-9f40-3d74a53ce38d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "HP Spectre x360 14 sở hữu CPU Intel Core i7-1355U, RAM 16GB, SSD 1TB và bút HP Rechargeable MPP 2.0, đáp ứng mọi nhu cầu sáng tạo.", 11.4m, false, 5, "HP Spectre x360 14", 34990000m, 30990000m, "HP,Spectre x360,OLED", "Laptop 2-in-1 HP Spectre x360 14 chính hãng, màn hình OLED tuyệt đẹp, hiệu năng mạnh mẽ.", "HP Spectre x360 14 OLED", 1.3m, "Laptop xoay gập 2-trong-1 với màn hình OLED 13.5\" sắc nét.", "HP-SPX360-14", "hp-spectre-x360-14", 20, 0, null, null },
                    { new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), 0, 0.0, null, new Guid("c79d08ad-4a6e-4a6a-9c68-537454b6ca96"), new Guid("f2be4427-7bda-4ab5-9f40-3d74a53ce38d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Lenovo ThinkPad X1 Carbon Gen 11 trang bị Intel Core i7-1370P, RAM 32GB, SSD 1TB, màn 2.8K, bàn phím ThinkPad trứ danh.", 12.8m, false, 5, "Lenovo ThinkPad X1 Carbon Gen 11", 38990000m, 33990000m, "Lenovo,ThinkPad,X1 Carbon", "Laptop doanh nhân Lenovo ThinkPad X1 Carbon Gen 11 bền bỉ, hiệu năng mạnh tại TVS Computer.", "ThinkPad X1 Carbon Gen 11 cao cấp", 1.1m, "ThinkPad X1 Carbon Gen 11 - chuẩn doanh nhân với độ bền MIL-STD.", "LN-X1C-G11", "lenovo-thinkpad-x1-carbon-gen11", 18, 0, null, null },
                    { new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), 0, 0.0, null, new Guid("c1f6418f-6cc6-4d62-b571-1a632d0105d7"), new Guid("0f9897e8-7b68-4cf3-8e4f-4f6881f2bc11"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Samsung 990 Pro sử dụng bộ nhớ V-NAND thế hệ mới, hỗ trợ phần mềm Magician, phù hợp gaming & creator.", 10.0m, false, 15, "Samsung 990 Pro 1TB NVMe PCIe 4.0", 4999000m, 4499000m, "Samsung,990 Pro,SSD,NVMe", "SSD Samsung 990 Pro 1TB PCIe 4.0 chính hãng tại TVS Computer.", "Samsung 990 Pro 1TB NVMe", 0.2m, "SSD Samsung 990 Pro 1TB tốc độ đọc 7450MB/s.", "SAM-990PRO-1TB", "samsung-990-pro-1tb", 60, 0, null, null },
                    { new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), 0, 0.0, null, new Guid("6d6ee87b-2a76-4e4a-8f4f-6d0b8b5bd4a1"), new Guid("f2be4427-7bda-4ab5-9f40-3d74a53ce38d"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "Dell XPS 13 9315 trang bị Intel Core i7-1360P, 16GB RAM LPDDR5 và SSD 512GB, phù hợp cho công việc di động cao cấp.", 12.1m, false, 5, "Dell XPS 13 9315", 32990000m, 28990000m, "Dell,XPS 13,Ultrabook", "Dell XPS 13 9315 viền mỏng, hiệu năng mạnh mẽ, bảo hành chính hãng tại TVS Computer.", "Dell XPS 13 9315 chính hãng", 1.2m, "Ultrabook 13 inch siêu nhẹ với màn hình InfinityEdge và thời lượng pin vượt trội.", "DL-XPS-9315", "dell-xps-13-9315", 15, 0, null, null },
                    { new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), 0, 0.0, null, new Guid("b2f18445-0a15-45ad-a41c-8d4782551d2e"), new Guid("c4e9ad7b-abe3-46a5-8a8d-28de0f4d9c83"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, "AMD Ryzen 9 7950X với 16 nhân 32 luồng, TDP 170W, hỗ trợ PCIe 5.0 & DDR5, phù hợp render & gaming.", 9.1m, false, 10, "AMD Ryzen 9 7950X", 16490000m, 14990000m, "AMD,Ryzen 9,7950X,CPU", "CPU AMD Ryzen 9 7950X chính hãng, hiệu năng tối ưu cho creator tại TVS Computer.", "CPU AMD Ryzen 9 7950X", 0.5m, "CPU Ryzen 9 7950X 16 nhân kiến trúc Zen 4.", "AMD-R9-7950X", "amd-ryzen-9-7950x", 35, 0, null, null }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("3c9c8d90-5a8a-4b9a-9d86-f74cf42f3d02"), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7") });

            migrationBuilder.InsertData(
                table: "ProductImages",
                columns: new[] { "ProductImageId", "AltText", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "DisplayOrder", "ImagePath", "IsDeleted", "IsPrimary", "ProductId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("1360df1f-6e4d-4f9a-8f74-27a1edb7bfc6"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/dell-xps-13-9315.jpg", false, true, new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null },
                    { new Guid("1c0851a5-1ba2-4574-91c4-2dae0aa2303a"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/components/corsair-vengeance-ddr5-32gb.jpg", false, true, new Guid("5ad4a9fa-8a4d-4c2e-90f1-5aeddfdc1ed4"), null, null },
                    { new Guid("3ce2ac1f-3ca1-4478-8e16-78de3b35a166"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/monitors/lg-ultragear-27gp950.jpg", false, true, new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null },
                    { new Guid("3d801394-fa3a-421e-9195-3e92228cf383"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/components/amd-ryzen-9-7950x.jpg", false, true, new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null },
                    { new Guid("4c2ddda2-3c53-4b2f-8c8f-27824269a1f0"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/pcs/tvs-creator-pro-z790.jpg", false, true, new Guid("c47cf9ab-fd55-48dd-8fdb-0a71b8d1d855"), null, null },
                    { new Guid("4f1f8f29-0c08-4f96-a707-1e5f7b57e421"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/gigabyte-aorus-15x.jpg", false, true, new Guid("5c01d1df-a436-46ee-bfa9-5b739d53295d"), null, null },
                    { new Guid("52cf9733-b19c-4de8-8ad6-7fd3be5bb4f9"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/lenovo-thinkpad-x1-carbon-gen11.jpg", false, true, new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null },
                    { new Guid("58de9845-f5f9-4ed8-a809-54a22be8fa95"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/asus-rog-strix-g16.jpg", false, true, new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null },
                    { new Guid("5bd0b71a-6c5c-4e63-a4db-ba4ac3b2de6d"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/pcs/tvs-cyber-raptor.jpg", false, true, new Guid("13f5ff76-8751-4f24-b336-900d43a7f2af"), null, null },
                    { new Guid("5f6f60f3-2be8-4556-a985-9299d5404ab9"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/monitors/dell-ultrasharp-u2723qe.jpg", false, true, new Guid("403f2d30-3e21-4652-86b8-409775d390d4"), null, null },
                    { new Guid("64ec4f9c-9114-4c08-9dc4-5c45aba30e83"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/components/wd-black-sn850x-2tb.jpg", false, true, new Guid("caa8dd12-73f6-4f47-a891-0652ddbd0c56"), null, null },
                    { new Guid("6a6ae82a-6c47-47f4-aebc-5e31191b21d5"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/gpu/asus-tuf-rtx-4070-ti.jpg", false, true, new Guid("0cb3d2de-47b7-4dcd-8f87-8127781d78b2"), null, null },
                    { new Guid("6fd12870-4352-40fa-9e64-33c4e0fb89fa"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/asus-zenbook-14-oled.jpg", false, true, new Guid("9e48a618-bd1f-4a3e-b8b4-8cf9952c98d0"), null, null },
                    { new Guid("7c11a84c-8faf-4175-8ca2-5b6f961f544b"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/gpu/nvidia-rtx-4090-fe.jpg", false, true, new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null },
                    { new Guid("969e3d2b-08c0-4f17-8ddb-36b4d598608a"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/acer-predator-helios-16.jpg", false, true, new Guid("c3a9af55-6bf9-4e7e-9df2-3ade41b1a2f5"), null, null },
                    { new Guid("a2a88310-9f38-4a70-90df-8c7a58b63e97"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/components/samsung-990-pro-1tb.jpg", false, true, new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null },
                    { new Guid("b0a62e38-2f45-4d68-a595-c088709c2bc8"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/hp-spectre-x360-14.jpg", false, true, new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null },
                    { new Guid("b295b7f6-4933-4ae4-99cb-944da733e071"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/laptops/msi-raider-ge78-hx.jpg", false, true, new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null },
                    { new Guid("be2d1cf0-fa0b-4b02-91a0-a1dc9e408a2c"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/peripherals/logitech-mx-master-3s.jpg", false, true, new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null },
                    { new Guid("f067217d-6f53-49a3-b3ed-74f8ec5eeff3"), null, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, "/uploads/products/components/intel-core-i9-14900k.jpg", false, true, new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null }
                });

            migrationBuilder.InsertData(
                table: "ProductSpecifications",
                columns: new[] { "ProductSpecificationId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "DisplayOrder", "IsDeleted", "Label", "ProductId", "UpdatedAt", "UpdatedBy", "Value" },
                values: new object[,]
                {
                    { new Guid("03f7b5be-8bc8-4eb2-8adc-0588d29aef37"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 2, false, "RAM", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "16GB LPDDR5 5200MHz" },
                    { new Guid("0fb2f6de-bf31-45f5-8670-0a307e1ebc16"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Số nhân", new Guid("9cf5b582-1d67-4cde-b693-18495df2da13"), null, null, "24 nhân (8P + 16E)" },
                    { new Guid("39f3be53-0d40-4cce-9714-3cfbe38e2466"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Trọng lượng", new Guid("d229df2c-637e-4af7-8f8b-864add863e61"), null, null, "1.12 kg" },
                    { new Guid("413ba064-64a6-4737-8f6d-56a7079fe3e5"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Màn hình", new Guid("7d65f277-8ee0-4565-929e-b3560e1ec8c8"), null, null, "17\" QHD+ 240Hz" },
                    { new Guid("4ad49b05-0ccb-4f5f-870f-bc262de91f49"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Kết nối", new Guid("829af3be-473d-4407-a1b4-221cefcbb40f"), null, null, "Bluetooth / Logi Bolt" },
                    { new Guid("97a04fdf-4d0f-4a51-ba24-4f768a2fb9bd"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Màn hình", new Guid("d0bd0b3f-34b6-4cf2-a0e7-6a4a0d72ab35"), null, null, "OLED 13.5\" 3K2K cảm ứng" },
                    { new Guid("a5f2dbe3-6186-4f66-b7b1-f18d6a78a2af"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Tần số quét", new Guid("9777084f-78f5-4f9b-9af5-7782251c1c97"), null, null, "144Hz (OC 160Hz)" },
                    { new Guid("a9ff2544-6b3b-4cc0-8f5d-9221a3721e4a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "GPU", new Guid("0af8fe75-5fb6-4ef4-9de8-9c64979b1f8b"), null, null, "NVIDIA GeForce RTX 4070 8GB" },
                    { new Guid("bcb8d739-7e57-4d3b-86dd-57e633f0cacb"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Tốc độ đọc", new Guid("d8a66d65-3432-4b46-88b3-4891e26ad336"), null, null, "7450MB/s" },
                    { new Guid("d71d0bfd-8747-4a43-8f64-88d0c0ff2c28"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "VRAM", new Guid("b2511ad3-68af-4bc0-8eba-3150ce9eeb43"), null, null, "24GB GDDR6X" },
                    { new Guid("da8c4a09-6c75-48b8-85c9-975f35d4051a"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "Socket", new Guid("f5db51be-6a5d-44f4-8d37-478255537c65"), null, null, "AM5" },
                    { new Guid("f8a9cf1a-968e-4d4c-9cd9-4eab6c0e7017"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("a95b084e-2b9f-4d48-8d28-8f8870bcb0b7"), null, null, 1, false, "CPU", new Guid("e4a79a66-7bf6-4d0c-bc63-7f787f5a4b37"), null, null, "Intel Core i7-1360P" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Slug",
                table: "Brands",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId_ProductId",
                table: "CartItems",
                columns: new[] { "CartId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_CartKey",
                table: "Carts",
                column: "CartKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentId",
                table: "Categories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoginHistories_UserId",
                table: "LoginHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderStatusHistories_OrderId",
                table: "OrderStatusHistories",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderSupportTickets_OrderId",
                table: "OrderSupportTickets",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderSupportTickets_OrderNumber",
                table: "OrderSupportTickets",
                column: "OrderNumber");

            migrationBuilder.CreateIndex(
                name: "IX_OrderSupportTickets_UserId",
                table: "OrderSupportTickets",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordHistories_UserId",
                table: "PasswordHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_Token",
                table: "PasswordResetTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetTokens_UserId",
                table: "PasswordResetTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecifications_ProductId",
                table: "ProductSpecifications",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRedemptions_PromotionId_UserId",
                table: "PromotionRedemptions",
                columns: new[] { "PromotionId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRedemptions_UserId",
                table: "PromotionRedemptions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_Code",
                table: "Promotions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReviewImages_ReviewId",
                table: "ReviewImages",
                column: "ReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_OrderId",
                table: "Reviews",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProductId",
                table: "Reviews",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaims_RoleId",
                table: "RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Roles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivities_UserId",
                table: "UserActivities",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaims_UserId",
                table: "UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogins_UserId",
                table: "UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Users",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Users",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "LoginHistories");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "OrderStatusHistories");

            migrationBuilder.DropTable(
                name: "OrderSupportTickets");

            migrationBuilder.DropTable(
                name: "PasswordHistories");

            migrationBuilder.DropTable(
                name: "PasswordResetTokens");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "ProductImages");

            migrationBuilder.DropTable(
                name: "ProductSpecifications");

            migrationBuilder.DropTable(
                name: "PromotionRedemptions");

            migrationBuilder.DropTable(
                name: "ReviewImages");

            migrationBuilder.DropTable(
                name: "RoleClaims");

            migrationBuilder.DropTable(
                name: "UserActivities");

            migrationBuilder.DropTable(
                name: "UserClaims");

            migrationBuilder.DropTable(
                name: "UserLogins");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserTokens");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Promotions");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
