using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Infrastructure.Options;
using WebElectrics.Infrastructure.Identity;
using WebElectrics.Services.Cart;
using WebElectrics.Services.Checkout;
using WebElectrics.Services.Invoices;
using WebElectrics.Services.Payments;

if (args.Length > 0)
{
    var command = args[0];
    if (string.Equals(command, "--hash-password", StringComparison.OrdinalIgnoreCase))
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage: dotnet run -- --hash-password <plainTextPassword>");
            return;
        }

        var hashed = PasswordHashingHelper.HashPassword(args[1]);
        Console.WriteLine(hashed);
        return;
    }

    if (string.Equals(command, "--verify-password", StringComparison.OrdinalIgnoreCase))
    {
        if (args.Length < 3)
        {
            Console.WriteLine("Usage: dotnet run -- --verify-password <hashedPassword> <plainTextPassword>");
            return;
        }

        var isValid = PasswordHashingHelper.VerifyPassword(args[1], args[2]);
        Console.WriteLine(isValid ? "Password match" : "Password mismatch");
        return;
    }
}

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.SignIn.RequireConfirmedEmail = true;
    })
    .AddEntityFrameworkStores<ShopDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    var lifetime = builder.Configuration.GetValue<int?>("PasswordReset:TokenLifetimeMinutes") ?? 15;
    options.TokenLifespan = TimeSpan.FromMinutes(lifetime);
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "TVSComputer.Auth";
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

builder.Services.AddHttpContextAccessor();
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.Configure<VnPayOptions>(builder.Configuration.GetSection("VNPay"));
builder.Services.AddTransient<IEmailSenderService, SmtpEmailSender>();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "TVSComputer.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromDays(7);
});
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IVnPayService, VnPayService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
