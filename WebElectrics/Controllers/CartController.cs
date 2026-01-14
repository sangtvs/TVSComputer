using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebElectrics.Services.Cart;

namespace WebElectrics.Controllers;

public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly ILogger<CartController> _logger;

    public CartController(ICartService cartService, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    [HttpGet("/cart")]
    public async Task<IActionResult> Index()
    {
        var model = await _cartService.GetCartAsync();
        return View(model);
    }

    [HttpPost("/cart/add")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Guid productId, int quantity = 1, string? returnUrl = null, bool goToCheckout = false)
    {
        try
        {
            await _cartService.AddToCartAsync(productId, quantity);
            TempData["CartSuccess"] = "Đã thêm sản phẩm vào giỏ hàng.";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể thêm sản phẩm {ProductId} vào giỏ hàng.", productId);
            TempData["CartError"] = ex.Message;
        }

        if (goToCheckout)
        {
            return RedirectToAction("Index", "Checkout");
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/cart/update")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Guid cartItemId, int quantity)
    {
        try
        {
            await _cartService.UpdateQuantityAsync(cartItemId, quantity);
            TempData["CartSuccess"] = "Đã cập nhật số lượng.";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Cập nhật số lượng thất bại cho cartItem {CartItemId}.", cartItemId);
            TempData["CartError"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/cart/remove")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(Guid cartItemId)
    {
        try
        {
            await _cartService.RemoveItemAsync(cartItemId);
            TempData["CartSuccess"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Xóa sản phẩm khỏi giỏ hàng thất bại {CartItemId}.", cartItemId);
            TempData["CartError"] = "Không thể xóa sản phẩm khỏi giỏ hàng.";
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost("/cart/clear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        await _cartService.ClearCartAsync();
        TempData["CartSuccess"] = "Giỏ hàng đã được làm trống.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("/cart/apply-coupon")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyCoupon(string? couponCode, string intent = "apply")
    {
        if (string.Equals(intent, "clear", StringComparison.OrdinalIgnoreCase))
        {
            couponCode = null;
        }

        var result = await _cartService.ApplyCouponAsync(couponCode);
        if (result.Success)
        {
            TempData["CartSuccess"] = result.Message;
        }
        else
        {
            TempData["CartError"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}

