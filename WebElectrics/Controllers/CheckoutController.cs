using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebElectrics.Models.Checkout;
using WebElectrics.Services.Cart;
using WebElectrics.Services.Checkout;
using WebElectrics.Services.Payments;

namespace WebElectrics.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ICheckoutService _checkoutService;
    private readonly ICartService _cartService;
    private readonly ILogger<CheckoutController> _logger;
    private readonly IVnPayService _vnPayService;

    public CheckoutController(
        ICheckoutService checkoutService,
        ICartService cartService,
        ILogger<CheckoutController> logger,
        IVnPayService vnPayService)
    {
        _checkoutService = checkoutService;
        _cartService = cartService;
        _logger = logger;
        _vnPayService = vnPayService;
    }

    [HttpGet("/checkout")]
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _checkoutService.GetCheckoutAsync();
            if (TempData["CheckoutError"] is string error && !string.IsNullOrWhiteSpace(error))
            {
                model.ErrorMessage = error;
            }
            return View(model);
        }
        catch (InvalidOperationException)
        {
            TempData["CartError"] = "Giỏ hàng đang trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
            return RedirectToAction("Index", "Cart");
        }
    }

    [HttpPost("/checkout/summary")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Summary([FromForm] CheckoutAddressViewModel address, [FromForm] CheckoutPaymentViewModel payment)
    {
        if (!ModelState.IsValid)
        {
            var model = await _checkoutService.GetCheckoutAsync();
            model.ErrorMessage = "Vui lòng kiểm tra lại thông tin giao hàng.";
            return View("Index", model);
        }

        var summary = await _checkoutService.RefreshSummaryAsync(address, payment);
        return PartialView("_Summary", summary);
    }

    [HttpPost("/checkout/submit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit([FromForm] CheckoutViewModel checkout)
    {
        var model = await _checkoutService.GetCheckoutAsync();

        if (!ModelState.IsValid)
        {
            model.ErrorMessage = "Vui lòng kiểm tra lại thông tin trước khi đặt hàng.";
            return View("Index", model);
        }

        try
        {
            var result = await _checkoutService.CreateOrderAsync(checkout);

            if (!string.IsNullOrWhiteSpace(result.PaymentRedirectUrl))
            {
                return Redirect(result.PaymentRedirectUrl);
            }

            TempData["CheckoutSuccess"] = result.OrderNumber;
            return RedirectToAction(nameof(Success));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tạo đơn hàng thất bại.");
            model.ErrorMessage = "Có lỗi xảy ra trong quá trình xử lý. Vui lòng thử lại sau.";
            return View("Index", model);
        }
    }

    [AllowAnonymous]
    [HttpGet("/payment/vnpay-return")]
    public async Task<IActionResult> VnPayReturn()
    {
        var result = await _vnPayService.ProcessReturnAsync(Request.Query);
        if (result.IsSuccess)
        {
            TempData["CheckoutSuccess"] = result.OrderNumber;
            return RedirectToAction(nameof(Success));
        }

        TempData["CheckoutError"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("/checkout/success")]
    public async Task<IActionResult> Success()
    {
        var orderNumber = TempData["CheckoutSuccess"] as string;
        if (string.IsNullOrWhiteSpace(orderNumber))
        {
            return RedirectToAction("Index", "Home");
        }

        var cartCount = await _cartService.GetCartItemsCountAsync();
        return View(model: (orderNumber, cartCount));
    }
}

