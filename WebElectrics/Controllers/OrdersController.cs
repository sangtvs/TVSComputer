using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Extensions;
using WebElectrics.Models.Orders;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Services.Invoices;
using WebElectrics.Services.Payments;

namespace WebElectrics.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly ShopDbContext _context;
    private readonly ILogger<OrdersController> _logger;
    private readonly IEmailSenderService _emailSender;
    private readonly IInvoiceService _invoiceService;
    private readonly IVnPayService _vnPayService;

    public OrdersController(
        ShopDbContext context,
        ILogger<OrdersController> logger,
        IEmailSenderService emailSender,
        IInvoiceService invoiceService,
        IVnPayService vnPayService)
    {
        _context = context;
        _logger = logger;
        _emailSender = emailSender;
        _invoiceService = invoiceService;
        _vnPayService = vnPayService;
    }

    [HttpGet("/orders")]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId.Value && !o.IsDeleted)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p!.Images)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var viewModel = orders.Select(MapToOrderListItem).ToList();
        return View(viewModel);
    }

    [HttpGet("/orders/{orderId:guid}")]
    public async Task<IActionResult> Detail(Guid orderId)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p!.Images)
            .Include(o => o.StatusHistories)
            .Where(o => o.UserId == userId.Value && o.OrderId == orderId && !o.IsDeleted)
            .FirstOrDefaultAsync();

        if (order == null)
        {
            _logger.LogWarning("Người dùng {UserId} truy cập order không tồn tại {OrderId}", userId, orderId);
            return RedirectToAction(nameof(Index));
        }

        var detail = MapToOrderDetail(order);
        return View(detail);
    }

    [Authorize]
    [HttpGet("/orders/{orderId:guid}/invoice")]
    public async Task<IActionResult> Invoice(Guid orderId)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.UserId == userId.Value && o.OrderId == orderId && !o.IsDeleted);

        if (order == null)
        {
            TempData["OrderError"] = "Không tìm thấy đơn hàng yêu cầu hóa đơn.";
            return RedirectToAction(nameof(Index));
        }

        if (!CanDownloadInvoice(order))
        {
            TempData["OrderError"] = "Hóa đơn chỉ khả dụng khi đơn hàng đã xác nhận và thanh toán thành công.";
            return RedirectToAction("Detail", new { orderId });
        }

        var invoice = await _invoiceService.GenerateInvoiceAsync(order);

        if (!order.IsInvoiceSent)
        {
            await _invoiceService.SendInvoiceEmailAsync(order, invoice);
            order.IsInvoiceSent = true;
            order.UpdatedAt = DateTimeOffset.UtcNow;
            order.UpdatedBy = userId.Value;
            await _context.SaveChangesAsync();
        }

        return File(invoice.Content, "application/pdf", invoice.FileName);
    }

    [Authorize]
    [HttpPost("/orders/{orderId:guid}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid orderId, string? reason)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var order = await _context.Orders
            .Include(o => o.StatusHistories)
            .FirstOrDefaultAsync(o => o.UserId == userId.Value && o.OrderId == orderId && !o.IsDeleted);

        if (order == null)
        {
            TempData["OrderError"] = "Không tìm thấy đơn hàng cần hủy.";
            return RedirectToAction(nameof(Index));
        }

        // Cho phép hủy đơn hàng trong bất kỳ trường hợp nào, miễn là chưa hoàn thành và chưa bị hủy
        if (order.Status == OrderStatus.Completed)
        {
            TempData["OrderError"] = "Không thể hủy đơn hàng đã hoàn thành.";
            return RedirectToAction("Detail", new { orderId });
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            TempData["OrderInfo"] = "Đơn hàng đã được hủy trước đó.";
            return RedirectToAction("Detail", new { orderId });
        }

        var previousStatus = order.Status;
        var invoiceFilePath = _invoiceService.GetInvoiceFilePath(order.OrderNumber);
        var shouldCancelInvoice = order.PaymentMethod == PaymentMethod.VnPay
                                  && order.PaymentStatus == PaymentStatus.Paid
                                  && order.IsInvoiceSent;

        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTimeOffset.UtcNow;
        order.UpdatedBy = userId.Value;
        order.Note = string.IsNullOrWhiteSpace(reason) ? order.Note : $"{order.Note}\n[Lý do hủy] {reason}".Trim();

        if (shouldCancelInvoice)
        {
            order.IsInvoiceSent = false;
        }

        order.StatusHistories.Add(new OrderStatusHistory
        {
            OrderStatusHistoryId = Guid.NewGuid(),
            OrderId = order.OrderId,
            FromStatus = previousStatus,
            ToStatus = OrderStatus.Cancelled,
            ChangedBy = userId.Value,
            Note = reason,
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId.Value
        });

        _context.OrderSupportTickets.Add(new OrderSupportTicket
        {
            OrderSupportTicketId = Guid.NewGuid(),
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            UserId = userId.Value,
            TicketType = OrderTicketType.Cancellation,
            Subject = $"Yêu cầu hủy đơn hàng #{order.OrderNumber}",
            Description = string.IsNullOrWhiteSpace(reason) ? "Khách hàng yêu cầu hủy đơn hàng." : reason,
            Status = "Closed",
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId.Value,
            ClosedAt = DateTimeOffset.UtcNow
        });

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Concurrency exception khi hủy đơn hàng {OrderId}. Đang thử reload và retry.", orderId);

            // Detach tất cả entities liên quan đến orderId để tránh conflict
            var entriesToDetach = _context.ChangeTracker.Entries()
                .Where(e => (e.Entity is Order o && o.OrderId == orderId) ||
                           (e.Entity is OrderStatusHistory h && h.OrderId == orderId) ||
                           (e.Entity is OrderSupportTicket t && t.OrderId == orderId) ||
                           (e.Entity is OrderItem i && i.OrderId == orderId))
                .ToList();

            foreach (var entry in entriesToDetach)
            {
                entry.State = EntityState.Detached;
            }

            // Query lại entity từ database với dữ liệu mới nhất (AsNoTracking để tránh conflict)
            var refreshedOrder = await _context.Orders
                .AsNoTracking()
                .Include(o => o.StatusHistories)
                .FirstOrDefaultAsync(o => o.UserId == userId.Value && o.OrderId == orderId && !o.IsDeleted);

            if (refreshedOrder == null)
            {
                TempData["OrderError"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction(nameof(Index));
            }

            // Nếu đã được hủy rồi thì coi như thành công
            if (refreshedOrder.Status == OrderStatus.Cancelled)
            {
                TempData["OrderInfo"] = "Đơn hàng đã được hủy trước đó.";
                return RedirectToAction("Detail", new { orderId });
            }

            // Kiểm tra lại điều kiện hủy - cho phép hủy trong bất kỳ trường hợp nào, miễn là chưa hoàn thành
            if (refreshedOrder.Status == OrderStatus.Completed)
            {
                TempData["OrderError"] = "Không thể hủy đơn hàng đã hoàn thành.";
                return RedirectToAction("Detail", new { orderId });
            }

            // Attach lại entity để có thể update
            _context.Orders.Attach(refreshedOrder);
            _context.Entry(refreshedOrder).State = EntityState.Modified;

            // Cập nhật lại với dữ liệu mới nhất
            previousStatus = refreshedOrder.Status;
            invoiceFilePath = _invoiceService.GetInvoiceFilePath(refreshedOrder.OrderNumber);
            shouldCancelInvoice = refreshedOrder.PaymentMethod == PaymentMethod.VnPay
                                  && refreshedOrder.PaymentStatus == PaymentStatus.Paid
                                  && refreshedOrder.IsInvoiceSent;

            refreshedOrder.Status = OrderStatus.Cancelled;
            refreshedOrder.UpdatedAt = DateTimeOffset.UtcNow;
            refreshedOrder.UpdatedBy = userId.Value;
            refreshedOrder.Note = string.IsNullOrWhiteSpace(reason)
                ? refreshedOrder.Note
                : $"{refreshedOrder.Note}\n[Lý do hủy] {reason}".Trim();

            if (shouldCancelInvoice)
            {
                refreshedOrder.IsInvoiceSent = false;
            }

            // Kiểm tra và thêm StatusHistory nếu chưa có
            var existingHistory = await _context.OrderStatusHistories
                .AnyAsync(h => h.OrderId == refreshedOrder.OrderId && h.ToStatus == OrderStatus.Cancelled);

            if (!existingHistory)
            {
                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderStatusHistoryId = Guid.NewGuid(),
                    OrderId = refreshedOrder.OrderId,
                    FromStatus = previousStatus,
                    ToStatus = OrderStatus.Cancelled,
                    ChangedBy = userId.Value,
                    Note = reason,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = userId.Value
                });
            }

            // Kiểm tra và thêm ticket nếu chưa có
            var existingTicket = await _context.OrderSupportTickets
                .AnyAsync(t => t.OrderId == refreshedOrder.OrderId &&
                              t.TicketType == OrderTicketType.Cancellation &&
                              t.Status == "Closed");

            if (!existingTicket)
            {
                _context.OrderSupportTickets.Add(new OrderSupportTicket
                {
                    OrderSupportTicketId = Guid.NewGuid(),
                    OrderId = refreshedOrder.OrderId,
                    OrderNumber = refreshedOrder.OrderNumber,
                    UserId = userId.Value,
                    TicketType = OrderTicketType.Cancellation,
                    Subject = $"Yêu cầu hủy đơn hàng #{refreshedOrder.OrderNumber}",
                    Description = string.IsNullOrWhiteSpace(reason) ? "Khách hàng yêu cầu hủy đơn hàng." : reason,
                    Status = "Closed",
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = userId.Value,
                    ClosedAt = DateTimeOffset.UtcNow
                });
            }

            // Cập nhật reference và thử lưu lại
            order = refreshedOrder;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException retryEx)
            {
                _logger.LogError(retryEx, "Vẫn gặp lỗi concurrency sau khi retry cho đơn hàng {OrderId}.", orderId);

                // Kiểm tra lại xem đơn hàng đã được hủy chưa (có thể đã được hủy bởi request khác)
                var finalCheck = await _context.Orders
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.OrderId == orderId && !o.IsDeleted);

                if (finalCheck != null && finalCheck.Status == OrderStatus.Cancelled)
                {
                    TempData["OrderInfo"] = "Đơn hàng đã được hủy.";
                    return RedirectToAction("Detail", new { orderId });
                }

                TempData["OrderError"] = "Không thể hủy đơn hàng do có xung đột dữ liệu. Vui lòng thử lại sau.";
                return RedirectToAction("Detail", new { orderId });
            }
        }

        if (shouldCancelInvoice)
        {
            _invoiceService.DeleteInvoiceIfExists(invoiceFilePath);
            await _invoiceService.SendInvoiceCancellationEmailAsync(order);
        }

        await _emailSender.SendEmailAsync(order.ShippingEmail,
            $"Xác nhận hủy đơn hàng #{order.OrderNumber}",
            BuildCancelEmailBody(order, reason, shouldCancelInvoice));

        TempData["OrderSuccess"] = "Đơn hàng đã được hủy thành công.";
        return RedirectToAction("Detail", new { orderId });
    }

    [Authorize]
    [HttpPost("/orders/retry-payment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RetryPayment(Guid orderId)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.UserId == userId.Value && o.OrderId == orderId && !o.IsDeleted);

        if (order == null)
        {
            TempData["OrderError"] = "Không tìm thấy đơn hàng cần thanh toán lại.";
            return RedirectToAction(nameof(Index));
        }

        if (!CanRetryPayment(order))
        {
            TempData["OrderError"] = "Đơn hàng này không thể thanh toán lại bằng VNPay.";
            return RedirectToAction("Detail", new { orderId });
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
        var url = await _vnPayService.CreatePaymentUrlAsync(orderId, ipAddress);
        return Redirect(url);
    }

    [Authorize]
    [HttpPost("/orders/support")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestSupport(OrderSupportRequestViewModel request)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.UserId == userId.Value && o.OrderId == request.OrderId && !o.IsDeleted);

        if (order == null)
        {
            TempData["OrderError"] = "Không tìm thấy đơn hàng để gửi hỗ trợ.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            TempData["OrderError"] = "Vui lòng điền đầy đủ thông tin yêu cầu hỗ trợ.";
            return RedirectToAction("Detail", new { orderId = request.OrderId });
        }

        _context.OrderSupportTickets.Add(new OrderSupportTicket
        {
            OrderSupportTicketId = Guid.NewGuid(),
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            UserId = userId.Value,
            TicketType = OrderTicketType.Support,
            Subject = $"Yêu cầu hỗ trợ đơn hàng #{order.OrderNumber}",
            Description = $"[{request.Topic}] {request.Description}",
            Status = "Open",
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId.Value
        });

        await _context.SaveChangesAsync();

        await _emailSender.SendEmailAsync(order.ShippingEmail,
            $"TVS Computer đã nhận yêu cầu hỗ trợ cho đơn #{order.OrderNumber}",
            BuildSupportEmailBody(order, request));

        _logger.LogInformation("Support request for order {OrderNumber} by user {UserId}. Topic: {Topic} - {Description}",
            order.OrderNumber, userId.Value, request.Topic, request.Description);

        TempData["OrderSuccess"] = "Yêu cầu hỗ trợ đã được gửi. TVS Computer sẽ liên hệ bạn trong thời gian sớm nhất.";
        return RedirectToAction("Detail", new { orderId = request.OrderId });
    }

    private static OrderListItemViewModel MapToOrderListItem(Domain.Entities.Order order)
    {
        var statusInfo = GetStatusInfo(order.Status);
        return new OrderListItemViewModel
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            StatusLabel = statusInfo.Label,
            StatusBadgeClass = statusInfo.BadgeClass,
            PaymentMethod = order.PaymentMethod == Domain.Enums.PaymentMethod.Cod ? "COD" : "VNPay",
            Products = order.Items.Select(i => new OrderListItemViewModel.OrderProductSummary(
                i.ProductName,
                i.Product?.Images.OrderByDescending(img => img.IsPrimary).ThenBy(img => img.DisplayOrder).FirstOrDefault()?.ImagePath ?? "/uploads/products/placeholder.svg",
                i.Quantity
            )).ToList()
        };
    }

    private static OrderDetailViewModel MapToOrderDetail(Domain.Entities.Order order)
    {
        var statusInfo = GetStatusInfo(order.Status);
        var paymentLabel = order.PaymentMethod == Domain.Enums.PaymentMethod.Cod ? "Thanh toán khi nhận hàng (COD)" : "VNPay";
        var paymentStatus = order.PaymentStatus switch
        {
            Domain.Enums.PaymentStatus.Pending => "Chưa thanh toán",
            Domain.Enums.PaymentStatus.Paid => "Đã thanh toán",
            Domain.Enums.PaymentStatus.Failed => "Thanh toán thất bại",
            Domain.Enums.PaymentStatus.Refunded => "Đã hoàn tiền",
            _ => "Đang xử lý"
        };

        var timeline = BuildTimeline(order);

        return new OrderDetailViewModel
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            CreatedAt = order.CreatedAt,
            Status = order.Status,
            StatusLabel = statusInfo.Label,
            StatusBadgeClass = statusInfo.BadgeClass,
            PaymentMethodLabel = paymentLabel,
            PaymentStatusLabel = paymentStatus,
            Subtotal = order.SubTotal,
            ShippingFee = order.ShippingFee,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            ShippingName = order.ShippingName,
            ShippingPhone = order.ShippingPhone,
            ShippingEmail = order.ShippingEmail,
            ShippingAddress = $"{order.ShippingAddress}, {order.ShippingWard}, {order.ShippingDistrict}, {order.ShippingProvince}",
            Note = order.Note ?? string.Empty,
            Items = order.Items.Select(i => new OrderDetailViewModel.OrderItemDetail(
                i.ProductName,
                i.Product?.Images.OrderByDescending(img => img.IsPrimary).ThenBy(img => img.DisplayOrder).FirstOrDefault()?.ImagePath ?? "/uploads/products/placeholder.svg",
                i.Quantity,
                i.UnitPrice,
                i.TotalPrice
            )).ToList(),
            Timeline = timeline,
            CanCancel = CanCancelOrder(order),
            CanRequestSupport = order.Status != OrderStatus.Cancelled,
            CanDownloadInvoice = CanDownloadInvoice(order),
            InvoiceSent = order.IsInvoiceSent,
            CanRetryPayment = CanRetryPayment(order)
        };
    }

    private static bool CanCancelOrder(Domain.Entities.Order order)
    {
        // Cho phép hủy đơn hàng trong bất kỳ trường hợp nào, miễn là chưa hoàn thành và chưa bị hủy
        return order.Status != OrderStatus.Completed && order.Status != OrderStatus.Cancelled;
    }

    private static bool CanDownloadInvoice(Domain.Entities.Order order)
    {
        var isPaid = order.PaymentStatus == PaymentStatus.Paid;
        var isConfirmedOrLater = order.Status >= OrderStatus.Confirmed && order.Status != OrderStatus.Cancelled;
        return isPaid && isConfirmedOrLater;
    }

    private static bool CanRetryPayment(Domain.Entities.Order order)
    {
        return order.PaymentMethod == PaymentMethod.VnPay
               && order.PaymentStatus == PaymentStatus.Failed
               && order.Status == OrderStatus.Pending;
    }

    private static IReadOnlyCollection<OrderTimelineItemViewModel> BuildTimeline(Domain.Entities.Order order)
    {
        var steps = new (OrderStatus Status, string Title, string Description)[]
        {
            (OrderStatus.Pending, "Chờ xác nhận", "Đơn hàng đã được tạo và chờ xác nhận"),
            (OrderStatus.Confirmed, "Đã xác nhận", "Đơn hàng đã được nhân viên xác nhận"),
            (OrderStatus.Preparing, "Đang chuẩn bị hàng", "Sản phẩm đang được đóng gói"),
            (OrderStatus.Shipping, "Đang giao hàng", "Đơn hàng đã bàn giao cho đơn vị vận chuyển"),
            (OrderStatus.Delivered, "Đang chờ xác nhận nhận hàng", "Đơn hàng đã giao tới địa chỉ"),
            (OrderStatus.Completed, "Hoàn tất", "Đơn hàng hoàn tất và đã thanh toán"),
            (OrderStatus.Cancelled, "Đã hủy", "Đơn hàng đã bị hủy")
        };

        var histories = order.StatusHistories ?? Enumerable.Empty<Domain.Entities.OrderStatusHistory>();

        var historyLookup = histories
            .OrderBy(h => h.CreatedAt)
            .GroupBy(h => h.ToStatus)
            .ToDictionary(g => g.Key, g => g.Last());

        var timeline = new List<OrderTimelineItemViewModel>();
        foreach (var step in steps)
        {
            var historyRecord = historyLookup.TryGetValue(step.Status, out var record) ? record : null;
            var isCancelledFlow = order.Status == OrderStatus.Cancelled;
            var isCompleted = step.Status == OrderStatus.Cancelled
                ? isCancelledFlow
                : order.Status >= step.Status && !isCancelledFlow;
            var isCurrent = order.Status == step.Status;

            if (step.Status == OrderStatus.Cancelled && !isCancelledFlow && historyRecord == null)
            {
                continue;
            }

            timeline.Add(new OrderTimelineItemViewModel
            {
                Status = step.Status,
                Title = step.Title,
                Description = step.Description,
                Timestamp = historyRecord?.CreatedAt ?? (isCompleted ? order.UpdatedAt ?? order.CreatedAt : null),
                IsCompleted = isCompleted,
                IsCurrent = isCurrent
            });
        }

        return timeline;
    }

    private static (string Label, string BadgeClass) GetStatusInfo(OrderStatus status) => status switch
    {
        OrderStatus.Pending => ("Chờ xác nhận", "bg-yellow-100 text-yellow-700"),
        OrderStatus.Confirmed => ("Đã xác nhận", "bg-blue-100 text-blue-700"),
        OrderStatus.Preparing => ("Đang chuẩn bị hàng", "bg-indigo-100 text-indigo-700"),
        OrderStatus.Shipping => ("Đang giao hàng", "bg-blue-100 text-blue-700"),
        OrderStatus.Delivered => ("Đã giao hàng", "bg-emerald-100 text-emerald-700"),
        OrderStatus.Completed => ("Hoàn tất", "bg-green-100 text-green-700"),
        OrderStatus.Cancelled => ("Đã hủy", "bg-red-100 text-red-700"),
        _ => ("Đang xử lý", "bg-gray-100 text-gray-600")
    };

    private static string BuildCancelEmailBody(Domain.Entities.Order order, string? reason, bool invoiceCancelled)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"<p>Xin chào {order.ShippingName},</p>");
        sb.AppendLine($"<p>Đơn hàng <strong>#{order.OrderNumber}</strong> của bạn đã được hủy thành công.</p>");
        if (!string.IsNullOrWhiteSpace(reason))
        {
            sb.AppendLine($"<p><strong>Lý do hủy:</strong> {System.Net.WebUtility.HtmlEncode(reason)}</p>");
        }
        if (invoiceCancelled)
        {
            sb.AppendLine("<p>Hóa đơn điện tử đi kèm đơn hàng cũng đã được hủy. Nếu bạn đã thanh toán online, khoản tiền sẽ được hoàn lại trong 3-5 ngày làm việc.</p>");
        }
        else
        {
            sb.AppendLine("<p>Nếu bạn đã thanh toán online, khoản tiền sẽ được hoàn lại trong 3-5 ngày làm việc.</p>");
        }
        sb.AppendLine("<p>Trân trọng,<br/>Đội ngũ TVS Computer</p>");
        return sb.ToString();
    }

    private static string BuildSupportEmailBody(Domain.Entities.Order order, OrderSupportRequestViewModel request)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"<p>Xin chào {order.ShippingName},</p>");
        sb.AppendLine($"<p>TVS Computer đã ghi nhận yêu cầu hỗ trợ cho đơn hàng <strong>#{order.OrderNumber}</strong>.</p>");
        sb.AppendLine($"<p><strong>Chủ đề:</strong> {System.Net.WebUtility.HtmlEncode(request.Topic)}</p>");
        sb.AppendLine($"<p><strong>Nội dung:</strong><br/>{System.Net.WebUtility.HtmlEncode(request.Description).Replace("\n", "<br/>")}</p>");
        sb.AppendLine("<p>Nhân viên của chúng tôi sẽ liên hệ lại với bạn trong thời gian sớm nhất.</p>");
        sb.AppendLine("<p>Trân trọng,<br/>Đội ngũ TVS Computer</p>");
        return sb.ToString();
    }
}

