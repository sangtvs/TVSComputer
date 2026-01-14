using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Infrastructure.Options;
using WebElectrics.Services.Invoices;
using System.Linq;

namespace WebElectrics.Services.Payments;

public class VnPayService : IVnPayService
{
    private readonly ShopDbContext _context;
    private readonly VnPayOptions _options;
    private readonly ILogger<VnPayService> _logger;
    private readonly IInvoiceService _invoiceService;

    public VnPayService(
        ShopDbContext context,
        IOptions<VnPayOptions> options,
        ILogger<VnPayService> logger,
        IInvoiceService invoiceService)
    {
        _context = context;
        _options = options.Value;
        _logger = logger;
        _invoiceService = invoiceService;
    }

    public async Task<string> CreatePaymentUrlAsync(Guid orderId, string ipAddress)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .FirstAsync(o => o.OrderId == orderId);

        var amount = ((long)(order.TotalAmount * 100)).ToString();
        var parameters = new SortedDictionary<string, string>
        {
            ["vnp_Version"] = _options.Version,
            ["vnp_Command"] = _options.Command,
            ["vnp_TmnCode"] = _options.TmnCode,
            ["vnp_Amount"] = amount,
            ["vnp_BankCode"] = "",
            ["vnp_CreateDate"] = DateTime.UtcNow.ToString("yyyyMMddHHmmss"),
            ["vnp_CurrCode"] = _options.CurrCode,
            ["vnp_IpAddr"] = ipAddress,
            ["vnp_Locale"] = _options.Locale,
            ["vnp_OrderInfo"] = $"Thanh toan don hang {order.OrderNumber}",
            ["vnp_OrderType"] = "other",
            ["vnp_ReturnUrl"] = _options.ReturnUrl,
            ["vnp_TxnRef"] = order.OrderNumber
        };

        var query = BuildQuery(parameters);
        var signData = BuildSignData(parameters);
        var secureHash = ComputeHash(_options.HashSecret, signData);

        return $"{_options.PaymentUrl}?{query}&vnp_SecureHash={secureHash}";
    }

    public async Task<VnPayReturnResult> ProcessReturnAsync(IQueryCollection query)
    {
        if (query == null || !query.Any())
        {
            return new VnPayReturnResult(false, string.Empty, "Không nhận được phản hồi từ VNPay.");
        }

        var responseCode = query["vnp_ResponseCode"].ToString();
        var secureHash = query["vnp_SecureHash"].ToString();
        var txnRef = query["vnp_TxnRef"].ToString();

        if (string.IsNullOrWhiteSpace(txnRef))
        {
            return new VnPayReturnResult(false, string.Empty, "Thiếu mã đơn hàng trong phản hồi.");
        }

        var parameters = query
            .Where(kvp => kvp.Key.StartsWith("vnp_") &&
                          kvp.Key != "vnp_SecureHash" &&
                          kvp.Key != "vnp_SecureHashType")
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToString());

        var signData = BuildSignData(new SortedDictionary<string, string>(parameters));
        var computedHash = ComputeHash(_options.HashSecret, signData);

        if (!string.Equals(secureHash, computedHash, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("VNPay signature mismatch for order {OrderNumber}.", txnRef);
            return new VnPayReturnResult(false, txnRef, "Chữ ký VNPay không hợp lệ.");
        }

        var order = await _context.Orders
            .Include(o => o.Items)
            .Include(o => o.StatusHistories)
            .FirstOrDefaultAsync(o => o.OrderNumber == txnRef);

        if (order == null)
        {
            return new VnPayReturnResult(false, txnRef, "Không tìm thấy đơn hàng tương ứng.");
        }

        var message = query["vnp_Message"].ToString();
        var transactionNo = query["vnp_TransactionNo"].ToString();
        var payDate = query["vnp_PayDate"].ToString();

        // Xử lý các mã lỗi VNPay
        var errorMessages = new Dictionary<string, string>
        {
            ["07"] = "Trừ tiền thành công. Giao dịch bị nghi ngờ (liên quan tới lừa đảo, giao dịch bất thường).",
            ["09"] = "Thẻ/Tài khoản chưa đăng ký dịch vụ InternetBanking.",
            ["10"] = "Xác thực thông tin thẻ/tài khoản không đúng. Quá 3 lần.",
            ["11"] = "Đã hết hạn chờ thanh toán. Xin vui lòng thực hiện lại giao dịch.",
            ["12"] = "Thẻ/Tài khoản bị khóa.",
            ["13"] = "Nhập sai mật khẩu xác thực giao dịch (OTP). Xin vui lòng thực hiện lại giao dịch.",
            ["51"] = "Tài khoản không đủ số dư để thực hiện giao dịch.",
            ["65"] = "Tài khoản đã vượt quá hạn mức giao dịch trong ngày.",
            ["75"] = "Ngân hàng thanh toán đang bảo trì.",
            ["79"] = "Nhập sai mật khẩu đăng nhập InternetBanking quá số lần quy định.",
            ["99"] = "Lỗi không xác định được. Vui lòng liên hệ VNPay để được hỗ trợ."
        };

        // Xử lý lỗi 72 - Lỗi kết nối tới hệ thống VNPay
        if (responseCode == "72")
        {
            _logger.LogWarning("VNPay error 72 for order {OrderNumber}: Lỗi kết nối tới hệ thống VNPay.", txnRef);
            
            var payment72 = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == order.OrderId && p.Method == PaymentMethod.VnPay);

            if (payment72 != null)
            {
                payment72.Status = PaymentStatus.Failed;
                payment72.ProviderResponse = JsonSerializer.Serialize(query.ToDictionary(k => k.Key, v => v.Value.ToString()));
                payment72.UpdatedAt = DateTimeOffset.UtcNow;
                payment72.UpdatedBy = order.UserId;
                await _context.SaveChangesAsync();
            }
            else
            {
                order.PaymentStatus = PaymentStatus.Failed;
                order.UpdatedAt = DateTimeOffset.UtcNow;
                order.UpdatedBy = order.UserId;
                await _context.SaveChangesAsync();
            }

            return new VnPayReturnResult(false, order.OrderNumber, "Lỗi kết nối tới hệ thống VNPay. Vui lòng thử lại sau hoặc liên hệ hỗ trợ.");
        }

        if (responseCode == "00")
        {
            var now = DateTimeOffset.UtcNow;
            if (order.PaymentStatus != PaymentStatus.Paid)
            {
                order.PaymentStatus = PaymentStatus.Paid;
                order.UpdatedAt = now;
                order.UpdatedBy = order.UserId;
            }

            var payment = await _context.Payments
                .FirstOrDefaultAsync(p => p.OrderId == order.OrderId && p.Method == PaymentMethod.VnPay);

            if (payment == null)
            {
                payment = new Payment
                {
                    PaymentId = Guid.NewGuid(),
                    OrderId = order.OrderId,
                    Method = PaymentMethod.VnPay,
                    Amount = order.TotalAmount,
                    CreatedAt = now,
                    CreatedBy = order.UserId
                };
                await _context.Payments.AddAsync(payment);
            }

            payment.Status = PaymentStatus.Paid;
            payment.TransactionCode = string.IsNullOrWhiteSpace(transactionNo) ? txnRef : transactionNo;
            payment.ProviderResponse = JsonSerializer.Serialize(query.ToDictionary(k => k.Key, v => v.Value.ToString()));
            payment.PaidAt = now;
            payment.UpdatedAt = now;
            payment.UpdatedBy = order.UserId;

            await _context.SaveChangesAsync();

            if (!order.IsInvoiceSent)
            {
                var invoice = await _invoiceService.GenerateInvoiceAsync(order);
                await _invoiceService.SendInvoiceEmailAsync(order, invoice);
                order.IsInvoiceSent = true;
                order.UpdatedAt = DateTimeOffset.UtcNow;
                await _context.SaveChangesAsync();
            }

            return new VnPayReturnResult(true, order.OrderNumber, "Thanh toán VNPay thành công.");
        }

        var failPayment = await _context.Payments
            .FirstOrDefaultAsync(p => p.OrderId == order.OrderId && p.Method == PaymentMethod.VnPay);

        if (failPayment != null)
        {
            failPayment.Status = PaymentStatus.Failed;
            failPayment.ProviderResponse = JsonSerializer.Serialize(query.ToDictionary(k => k.Key, v => v.Value.ToString()));
            failPayment.UpdatedAt = DateTimeOffset.UtcNow;
            failPayment.UpdatedBy = order.UserId;
            await _context.SaveChangesAsync();
        }

        await _context.SaveChangesAsync();

        // Lấy thông báo lỗi chi tiết nếu có
        var errorMessage = errorMessages.TryGetValue(responseCode, out var detailedMessage) 
            ? detailedMessage 
            : (string.IsNullOrWhiteSpace(message) ? $"Thanh toán VNPay không thành công. Mã lỗi: {responseCode}" : message);

        _logger.LogWarning("VNPay payment failed for order {OrderNumber}. ResponseCode: {ResponseCode}, Message: {Message}", 
            order.OrderNumber, responseCode, errorMessage);

        return new VnPayReturnResult(false, order.OrderNumber, errorMessage);
    }

    private static string BuildQuery(SortedDictionary<string, string> parameters)
    {
        return string.Join("&", parameters
            .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))
            .Select(kvp => $"{kvp.Key}={WebUtility.UrlEncode(kvp.Value)}"));
    }

    private static string BuildSignData(SortedDictionary<string, string> parameters)
    {
        return string.Join("&", parameters
            .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))
            .Select(kvp => $"{kvp.Key}={WebUtility.UrlEncode(kvp.Value)}"));
    }

    private static string ComputeHash(string secret, string data)
    {
        using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(secret));
        var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return BitConverter.ToString(hashBytes).Replace("-", string.Empty);
    }

}

