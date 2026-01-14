using System.Security.Claims;
using System.Text;
using System.IO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Models.Account;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Extensions;

namespace WebElectrics.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
    private readonly IEmailSenderService _emailSender;
    private readonly ShopDbContext _context;
    private readonly ILogger<AccountController> _logger;
    private readonly IMemoryCache _memoryCache;
    private readonly IConfiguration _configuration;

    private const string CustomerRoleName = "Customer";
    private const string AdminRoleName = "Admin";

    private readonly IWebHostEnvironment _environment;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<ApplicationRole> roleManager,
        IPasswordHasher<ApplicationUser> passwordHasher,
        IEmailSenderService emailSender,
        ShopDbContext context,
        ILogger<AccountController> logger,
        IMemoryCache memoryCache,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
        _context = context;
        _logger = logger;
        _memoryCache = memoryCache;
        _configuration = configuration;
        _environment = environment;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existingUser = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (existingUser != null)
        {
            ModelState.AddModelError(string.Empty, "Email đã được sử dụng. Vui lòng chọn email khác.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim().ToLowerInvariant(),
            Email = model.Email.Trim(),
            FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await EnsureCustomerRoleExistsAsync();
        await _userManager.AddToRoleAsync(user, CustomerRoleName);

        await _context.PasswordHistories.AddAsync(new PasswordHistory
        {
            PasswordHistoryId = Guid.NewGuid(),
            UserId = user.Id,
            PasswordHash = user.PasswordHash ?? string.Empty,
            ChangedAt = DateTimeOffset.UtcNow,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = user.Id
        });

        await _context.UserActivities.AddAsync(new UserActivity
        {
            UserActivityId = Guid.NewGuid(),
            UserId = user.Id,
            Action = "Register",
            IpAddress = GetClientIp(),
            UserAgent = GetUserAgent(),
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = user.Id
        });

        await _context.SaveChangesAsync();

        await SendEmailConfirmationAsync(user);

        _logger.LogInformation("Người dùng {Email} đã đăng ký thành công.", user.Email);

        return RedirectToAction(nameof(RegisterConfirmation), new { email = user.Email });
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult RegisterConfirmation(string email)
    {
        ViewData["Email"] = email;
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(Guid userId, string token)
    {
        if (userId == Guid.Empty || string.IsNullOrWhiteSpace(token))
        {
            return View("ConfirmEmailResult", false);
        }

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return View("ConfirmEmailResult", false);
        }

        var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

        if (result.Succeeded)
        {
            user.EmailConfirmedManually = true;
            user.UpdatedAt = DateTimeOffset.UtcNow;
            await _userManager.UpdateAsync(user);

            await _context.UserActivities.AddAsync(new UserActivity
            {
                UserActivityId = Guid.NewGuid(),
                UserId = user.Id,
                Action = "ConfirmEmail",
                IpAddress = GetClientIp(),
                UserAgent = GetUserAgent(),
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = user.Id
            });
            await _context.SaveChangesAsync();

            return View("ConfirmEmailResult", true);
        }

        return View("ConfirmEmailResult", false);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        var ipAddress = GetClientIp();
        var userAgent = GetUserAgent();

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        if (!user.EmailConfirmed)
        {
            ModelState.AddModelError(string.Empty, "Tài khoản chưa xác thực email. Vui lòng kiểm tra email.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Tài khoản đã bị khóa. Vui lòng liên hệ hỗ trợ.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user.UserName!,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        await _context.LoginHistories.AddAsync(new LoginHistory
        {
            LoginHistoryId = Guid.NewGuid(),
            UserId = user.Id,
            IpAddress = ipAddress,
            DeviceInfo = userAgent,
            IsSuccessful = result.Succeeded,
            LoggedAt = DateTimeOffset.UtcNow,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = user.Id
        });

        await _context.SaveChangesAsync();

        if (result.Succeeded)
        {
            user.LastLoginAt = DateTimeOffset.UtcNow;
            user.FailedLoginCount = 0;
            await _userManager.ResetAccessFailedCountAsync(user);
            await _userManager.UpdateAsync(user);

            await _context.UserActivities.AddAsync(new UserActivity
            {
                UserActivityId = Guid.NewGuid(),
                UserId = user.Id,
                Action = "Login",
                IpAddress = ipAddress,
                UserAgent = userAgent,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = user.Id
            });
            await _context.SaveChangesAsync();

            _logger.LogInformation("Người dùng {Email} đăng nhập thành công.", user.Email);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (await _userManager.IsInRoleAsync(user, AdminRoleName))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Home");
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Tài khoản {Email} tạm thời bị khóa.", user.Email);
            ModelState.AddModelError(string.Empty, "Tài khoản tạm thời bị khóa do đăng nhập sai quá nhiều lần. Vui lòng thử lại sau 15 phút.");
            return View(model);
        }

        user.FailedLoginCount = await _userManager.GetAccessFailedCountAsync(user);
        await _userManager.UpdateAsync(user);

        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userId, out var guid))
        {
            await _context.UserActivities.AddAsync(new UserActivity
            {
                UserActivityId = Guid.NewGuid(),
                UserId = guid,
                Action = "Logout",
                IpAddress = GetClientIp(),
                UserAgent = GetUserAgent(),
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = guid
            });
            await _context.SaveChangesAsync();
        }

        await _signInManager.SignOutAsync();

        if (HttpContext.Session != null)
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete(".AspNetCore.Session");
        }

        TempData?.Clear();
        if (_memoryCache is MemoryCache memoryCache)
        {
            memoryCache.Compact(1.0);
        }

        Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var ipAddress = GetClientIp();
        if (IsRateLimited(ipAddress))
        {
            ModelState.AddModelError(string.Empty, "Bạn đã yêu cầu đặt lại mật khẩu quá nhiều lần. Vui lòng thử lại sau.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user != null && user.EmailConfirmed)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var expiresMinutes = _configuration.GetValue<int?>("PasswordReset:TokenLifetimeMinutes") ?? 15;
            var passwordResetToken = new PasswordResetToken
            {
                PasswordResetTokenId = Guid.NewGuid(),
                UserId = user.Id,
                Token = encodedToken,
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(expiresMinutes),
                IsUsed = false,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = user.Id
            };

            await _context.PasswordResetTokens.AddAsync(passwordResetToken);
            await _context.UserActivities.AddAsync(new UserActivity
            {
                UserActivityId = Guid.NewGuid(),
                UserId = user.Id,
                Action = "PasswordResetRequested",
                IpAddress = ipAddress,
                UserAgent = GetUserAgent(),
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = user.Id
            });
            await _context.SaveChangesAsync();

            var callbackUrl = Url.Action(
                nameof(ResetPassword),
                "Account",
                new { token = encodedToken, email = user.Email },
                Request.Scheme);

            await _emailSender.SendEmailAsync(
                user.Email!,
                "Đặt lại mật khẩu - TVS Computer",
                BuildForgotPasswordEmailBody(user.FullName, callbackUrl!, expiresMinutes));
        }

        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        return await RenderProfileViewAsync(false);
    }

    [Authorize(Roles = AdminRoleName)]
    [HttpGet("Account/Admin/Profile")]
    public async Task<IActionResult> AdminProfile()
    {
        return await RenderProfileViewAsync(true);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model, IFormFile? avatarFile, string? croppedAvatar)
    {
        return await HandleProfilePostAsync(model, avatarFile, croppedAvatar, false);
    }

    [Authorize(Roles = AdminRoleName)]
    [HttpPost("Account/Admin/Profile")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdminProfile(ProfileViewModel model, IFormFile? avatarFile, string? croppedAvatar)
    {
        return await HandleProfilePostAsync(model, avatarFile, croppedAvatar, true);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(string token, string email)
    {
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(email))
        {
            return View("ResetPasswordInvalid");
        }

        var user = await _userManager.FindByEmailAsync(email.Trim());
        if (user == null)
        {
            return View("ResetPasswordInvalid");
        }

        var storedToken = await _context.PasswordResetTokens
            .Where(x => x.UserId == user.Id && x.Token == token)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

        if (storedToken == null || storedToken.IsUsed || storedToken.ExpiresAt < DateTimeOffset.UtcNow)
        {
            return View("ResetPasswordInvalid");
        }

        var viewModel = new ResetPasswordViewModel
        {
            Token = token,
            Email = email
        };

        return View(viewModel);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        var storedToken = await _context.PasswordResetTokens
            .Where(x => x.UserId == user.Id && x.Token == model.Token)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();

        if (storedToken == null || storedToken.IsUsed || storedToken.ExpiresAt < DateTimeOffset.UtcNow)
        {
            return View("ResetPasswordInvalid");
        }

        var recentHistories = await _context.PasswordHistories
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x => x.ChangedAt)
            .Take(3)
            .ToListAsync();

        foreach (var history in recentHistories)
        {
            var verification = _passwordHasher.VerifyHashedPassword(user, history.PasswordHash, model.Password);
            if (verification == PasswordVerificationResult.Success)
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu mới không được trùng với 3 mật khẩu gần nhất.");
                return View(model);
            }
        }

        var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token));
        var resetResult = await _userManager.ResetPasswordAsync(user, decodedToken, model.Password);
        if (!resetResult.Succeeded)
        {
            foreach (var error in resetResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        storedToken.IsUsed = true;
        storedToken.UpdatedAt = DateTimeOffset.UtcNow;
        storedToken.UpdatedBy = user.Id;

        var updatedUser = await _userManager.FindByIdAsync(user.Id.ToString());

        await _context.PasswordHistories.AddAsync(new PasswordHistory
        {
            PasswordHistoryId = Guid.NewGuid(),
            UserId = user.Id,
            PasswordHash = updatedUser?.PasswordHash ?? string.Empty,
            ChangedAt = DateTimeOffset.UtcNow,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = user.Id
        });

        await _context.UserActivities.AddAsync(new UserActivity
        {
            UserActivityId = Guid.NewGuid(),
            UserId = user.Id,
            Action = "PasswordReset",
            IpAddress = GetClientIp(),
            UserAgent = GetUserAgent(),
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = user.Id
        });

        await _userManager.UpdateSecurityStampAsync(user);

        await _context.SaveChangesAsync();

        await _emailSender.SendEmailAsync(
            user.Email!,
            "Mật khẩu đã được thay đổi - TVS Computer",
            BuildPasswordChangedEmailBody(user.FullName));

        return RedirectToAction(nameof(ResetPasswordConfirmation));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private string GetClientIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
    }

    private string GetUserAgent()
    {
        return Request.Headers.UserAgent.ToString();
    }

    private async Task EnsureCustomerRoleExistsAsync()
    {
        if (!await _roleManager.RoleExistsAsync(CustomerRoleName))
        {
            var role = new ApplicationRole
            {
                Id = Guid.NewGuid(),
                Name = CustomerRoleName,
                NormalizedName = CustomerRoleName.ToUpperInvariant(),
                Description = "Khách hàng",
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Không thể tạo role Customer: {Errors}", errors);
                throw new InvalidOperationException("Không thể tạo role mặc định.");
            }
        }
    }

    private async Task SendEmailConfirmationAsync(ApplicationUser user)
    {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var callbackUrl = Url.Action(
            nameof(ConfirmEmail),
            "Account",
            new { userId = user.Id, token = encodedToken },
            Request.Scheme);

        await _emailSender.SendEmailAsync(
            user.Email!,
            "Xác thực tài khoản - TVS Computer",
            BuildConfirmEmailBody(user.FullName, callbackUrl!));
    }

    private bool IsRateLimited(string ipAddress)
    {
        var maxRequests = _configuration.GetValue<int?>("PasswordReset:MaxRequestsPerWindow") ?? 3;
        var windowMinutes = _configuration.GetValue<int?>("PasswordReset:WindowMinutes") ?? 15;
        var hourlyLimit = _configuration.GetValue<int?>("PasswordReset:MaxRequestsPerHourForIp") ?? 10;

        var windowKey = $"ForgotPasswordRate:{ipAddress}";
        var windowCount = IncrementCacheCounter(windowKey, TimeSpan.FromMinutes(windowMinutes));

        var hourKey = $"ForgotPasswordRateHour:{ipAddress}:{DateTimeOffset.UtcNow:yyyyMMddHH}";
        var hourCount = IncrementCacheCounter(hourKey, TimeSpan.FromHours(1));

        if (hourCount > hourlyLimit)
        {
            _logger.LogWarning("Phát hiện IP {IpAddress} yêu cầu đặt lại mật khẩu {Count} lần trong 1 giờ.", ipAddress, hourCount);
        }

        return windowCount > maxRequests;
    }

    private int IncrementCacheCounter(string key, TimeSpan ttl)
    {
        var counter = _memoryCache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = ttl;
            return 0;
        });

        counter++;
        _memoryCache.Set(key, counter, ttl);
        return counter;
    }

    private static string BuildConfirmEmailBody(string fullName, string callbackUrl)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<p>Xin chào {fullName},</p>");
        sb.AppendLine("<p>Cảm ơn bạn đã đăng ký tài khoản tại <strong>TVS Computer</strong>.</p>");
        sb.AppendLine("<p>Vui lòng nhấn vào liên kết dưới đây để xác thực tài khoản:</p>");
        sb.AppendLine($"<p><a href=\"{callbackUrl}\" style=\"background-color:#2563eb;color:#fff;padding:12px 24px;text-decoration:none;border-radius:8px;\">Xác thực tài khoản</a></p>");
        sb.AppendLine("<p>Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email.</p>");
        sb.AppendLine("<p>Trân trọng,<br/>TVS Computer</p>");
        return sb.ToString();
    }

    private static string BuildForgotPasswordEmailBody(string fullName, string callbackUrl, int expiresMinutes)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<p>Xin chào {fullName},</p>");
        sb.AppendLine("<p>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản TVS Computer của bạn.</p>");
        sb.AppendLine("<p>Nhấn vào liên kết dưới đây để đặt lại mật khẩu:</p>");
        sb.AppendLine($"<p><a href=\"{callbackUrl}\" style=\"background-color:#2563eb;color:#fff;padding:12px 24px;text-decoration:none;border-radius:8px;\">Đặt lại mật khẩu</a></p>");
        sb.AppendLine($"<p>Liên kết sẽ hết hạn sau <strong>{expiresMinutes} phút</strong>.</p>");
        sb.AppendLine("<p>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này.</p>");
        sb.AppendLine("<p>Trân trọng,<br/>TVS Computer</p>");
        return sb.ToString();
    }

    private static string BuildPasswordChangedEmailBody(string fullName)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"<p>Xin chào {fullName},</p>");
        sb.AppendLine("<p>Mật khẩu tài khoản TVS Computer của bạn vừa được thay đổi thành công.</p>");
        sb.AppendLine("<p>Nếu bạn không thực hiện thao tác này, vui lòng liên hệ ngay với đội ngũ hỗ trợ của chúng tôi.</p>");
        sb.AppendLine("<p>Trân trọng,<br/>TVS Computer</p>");
        return sb.ToString();
    }

    private static bool IsSupportedImage(IFormFile file)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var sizeLimit = 2 * 1024 * 1024; // 2MB
        return allowedExtensions.Contains(extension) && file.Length <= sizeLimit;
    }

    private async Task<IActionResult> RenderProfileViewAsync(bool isAdminView)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var user = await _userManager.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId.Value);

        if (user == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var model = new ProfileViewModel
        {
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            DefaultShippingAddress = user.DefaultShippingAddress,
            Address = user.Address,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
            AvatarUrl = string.IsNullOrWhiteSpace(user.AvatarUrl)
                ? "/uploads/avatars/default-avatar.svg"
                : user.AvatarUrl
        };

        return isAdminView
            ? View("~/Areas/Admin/Views/Account/Profile.cshtml", model)
            : View(model);
    }

    private async Task<IActionResult> HandleProfilePostAsync(ProfileViewModel model, IFormFile? avatarFile, string? croppedAvatar, bool isAdminView)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null)
        {
            return RedirectToAction(nameof(Login));
        }

        IActionResult ReturnView()
        {
            model.Email = user.Email ?? string.Empty;
            model.CreatedAt = user.CreatedAt;
            model.LastLoginAt = user.LastLoginAt;
            model.AvatarUrl = string.IsNullOrWhiteSpace(user.AvatarUrl)
                ? "/uploads/avatars/default-avatar.svg"
                : user.AvatarUrl;

            return isAdminView
                ? View("~/Areas/Admin/Views/Account/Profile.cshtml", model)
                : View(model);
        }

        if (!ModelState.IsValid)
        {
            return ReturnView();
        }

        user.FullName = model.FullName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim();
        user.DefaultShippingAddress = string.IsNullOrWhiteSpace(model.DefaultShippingAddress) ? null : model.DefaultShippingAddress.Trim();
        user.Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim();
        user.UpdatedAt = DateTimeOffset.UtcNow;

        if (!string.IsNullOrWhiteSpace(croppedAvatar))
        {
            try
            {
                var base64Data = croppedAvatar;
                var commaIndex = base64Data.IndexOf(',');
                if (commaIndex >= 0)
                {
                    base64Data = base64Data[(commaIndex + 1)..];
                }

                var imageBytes = Convert.FromBase64String(base64Data);
                if (imageBytes.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError(string.Empty, "Ảnh sau khi crop vượt quá 2MB.");
                    return ReturnView();
                }

                var fileName = $"{user.Id:N}-{DateTime.UtcNow:yyyyMMddHHmmss}.png";
                var relativePath = Path.Combine("uploads", "avatars", fileName);
                var physicalPath = Path.Combine(_environment.WebRootPath, relativePath);

                Directory.CreateDirectory(Path.GetDirectoryName(physicalPath)!);
                await System.IO.File.WriteAllBytesAsync(physicalPath, imageBytes);
                user.AvatarUrl = "/" + relativePath.Replace("\\", "/");
            }
            catch (FormatException)
            {
                ModelState.AddModelError(string.Empty, "Ảnh đại diện không hợp lệ.");
                return ReturnView();
            }
        }
        else if (avatarFile != null && avatarFile.Length > 0)
        {
            if (!IsSupportedImage(avatarFile))
            {
                ModelState.AddModelError(string.Empty, "Ảnh đại diện phải là JPG hoặc PNG và không vượt quá 2MB.");
                return ReturnView();
            }

            var fileName = $"{user.Id:N}-{DateTime.UtcNow:yyyyMMddHHmmss}{Path.GetExtension(avatarFile.FileName)}";
            var relativePath = Path.Combine("uploads", "avatars", fileName);
            var physicalPath = Path.Combine(_environment.WebRootPath, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(physicalPath)!);
            using (var stream = System.IO.File.Create(physicalPath))
            {
                await avatarFile.CopyToAsync(stream);
            }

            user.AvatarUrl = "/" + relativePath.Replace("\\", "/");
        }

        if (!string.IsNullOrWhiteSpace(model.NewPassword))
        {
            if (string.IsNullOrWhiteSpace(model.CurrentPassword))
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Vui lòng nhập mật khẩu hiện tại để đổi mật khẩu.");
                return ReturnView();
            }

            var passwordCheck = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
            if (!passwordCheck)
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Mật khẩu hiện tại không đúng.");
                return ReturnView();
            }

            var changeResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!changeResult.Succeeded)
            {
                foreach (var error in changeResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return ReturnView();
            }

            TempData["PasswordChanged"] = true;
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return ReturnView();
        }

        TempData["ProfileSuccess"] = "Đã cập nhật thông tin tài khoản.";

        return isAdminView
            ? RedirectToAction(nameof(AdminProfile))
            : RedirectToAction(nameof(Profile));
    }
}

