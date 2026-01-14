using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Extensions;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Models.Admin.Orders;
using WebElectrics.Services.Invoices;
using Microsoft.Extensions.Logging;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly ShopDbContext _context;
    private readonly ILogger<OrdersController> _logger;
    private readonly IInvoiceService _invoiceService;
    private readonly IEmailSenderService _emailSender;

    private const int PageSize = 10;

    public OrdersController(
        ShopDbContext context,
        ILogger<OrdersController> logger,
        IInvoiceService invoiceService,
        IEmailSenderService emailSender)
    {
        _context = context;
        _logger = logger;
        _invoiceService = invoiceService;
        _emailSender = emailSender;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] OrderStatus? status,
        [FromQuery] PaymentStatus? paymentStatus,
        [FromQuery] PaymentMethod? paymentMethod,
        [FromQuery] string? search,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1)
    {
        page = Math.Max(1, page);

        ViewData["Title"] = "Quản lý đơn hàng";
        ViewData["Breadcrumb"] = "Đơn hàng";

        var query = _context.Orders
            .AsNoTracking()
            .Where(o => !o.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            var likePattern = $"%{keyword}%";
            query = query.Where(o =>
                EF.Functions.Like(o.OrderNumber, likePattern) ||
                EF.Functions.Like(o.ShippingName, likePattern) ||
                EF.Functions.Like(o.ShippingPhone, likePattern) ||
                EF.Functions.Like(o.ShippingEmail, likePattern));
        }

        if (paymentStatus.HasValue)
        {
            query = query.Where(o => o.PaymentStatus == paymentStatus.Value);
        }

        if (paymentMethod.HasValue)
        {
            query = query.Where(o => o.PaymentMethod == paymentMethod.Value);
        }

        if (fromDate.HasValue)
        {
            var localStart = DateTime.SpecifyKind(fromDate.Value.Date, DateTimeKind.Local);
            var start = new DateTimeOffset(localStart);
            query = query.Where(o => o.CreatedAt >= start);
        }

        if (toDate.HasValue)
        {
            var localEnd = DateTime.SpecifyKind(toDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Local);
            var end = new DateTimeOffset(localEnd);
            query = query.Where(o => o.CreatedAt <= end);
        }

        var rawStatusCounts = await query
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var statusTuples = rawStatusCounts
            .Select(x => (x.Status, x.Count))
            .ToList();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var orders = await query
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var orderViewModels = orders
            .Select(MapToListItem)
            .ToList();

        var counters = BuildStatusCounters(statusTuples, status, totalItems);

        var viewModel = new AdminOrderIndexViewModel
        {
            Filters = new AdminOrderFilterViewModel
            {
                Status = status,
                PaymentStatus = paymentStatus,
                PaymentMethod = paymentMethod,
                Search = search,
                FromDate = fromDate,
                ToDate = toDate
            },
            Orders = orderViewModels,
            StatusCounters = counters,
            Pagination = new AdminOrderPaginationInfo
            {
                CurrentPage = page,
                PageSize = PageSize,
                TotalItems = totalItems
            }
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id)
    {
        ViewData["Title"] = "Chi tiết đơn hàng";
        ViewData["Breadcrumb"] = "Chi tiết đơn hàng";

        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .Include(o => o.StatusHistories)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == id && !o.IsDeleted);

        if (order == null)
        {
            return NotFound();
        }

        var supportTickets = await _context.OrderSupportTickets
            .AsNoTracking()
            .Where(t => t.OrderId == order.OrderId && !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        var adminIds = order.StatusHistories
            .Select(h => h.ChangedBy)
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        var adminLookup = await _context.Users
            .Where(u => adminIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => string.IsNullOrWhiteSpace(u.FullName) ? u.Email ?? "Quản trị viên" : u.FullName);

        var detailViewModel = MapToDetail(order, supportTickets, adminLookup);

        return View(detailViewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(AdminOrderStatusChangeInputModel input)
    {
        if (!ModelState.IsValid)
        {
            TempData["OrderError"] = "Dữ liệu không hợp lệ.";
            return DetermineReturnUrl(input.ReturnUrl, input.OrderId);
        }

        var adminId = User.GetUserId();
        if (adminId == null)
        {
            return RedirectToAction("Login", "Account", new { area = "" });
        }

        var order = await _context.Orders
            .Include(o => o.Items)
            .Include(o => o.StatusHistories)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == input.OrderId && !o.IsDeleted);

        if (order == null)
        {
            TempData["OrderError"] = "Không tìm thấy đơn hàng.";
            return DetermineReturnUrl(input.ReturnUrl, input.OrderId);
        }

        if (order.Status == input.NewStatus)
        {
            TempData["OrderError"] = "Đơn hàng đã ở trạng thái yêu cầu.";
            return DetermineReturnUrl(input.ReturnUrl, input.OrderId);
        }

        var allowedOptions = GetStatusOptions(order);
        var targetOption = allowedOptions.FirstOrDefault(o => o.Value == input.NewStatus);
        if (targetOption == null)
        {
            TempData["OrderError"] = "Trạng thái mới không hợp lệ cho đơn hàng này.";
            return DetermineReturnUrl(input.ReturnUrl, input.OrderId);
        }

        if (targetOption.RequiresNote && string.IsNullOrWhiteSpace(input.Note))
        {
            TempData["OrderError"] = "Vui lòng nhập ghi chú cho thao tác này.";
            return DetermineReturnUrl(input.ReturnUrl, input.OrderId);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var previousStatus = order.Status;
        order.Status = input.NewStatus;
        order.UpdatedAt = DateTimeOffset.UtcNow;
        order.UpdatedBy = adminId.Value;

        var codPaymentMarkedPaid = false;

        if (!string.IsNullOrWhiteSpace(input.Note))
        {
            var note = input.Note.Trim();
            order.Note = string.IsNullOrWhiteSpace(order.Note)
                ? note
                : $"{order.Note}\n[Quản trị viên] {note}";
        }

        if (order.Status == OrderStatus.Completed)
        {
            order.CompletedAt = DateTimeOffset.UtcNow;

            if (order.PaymentMethod == PaymentMethod.Cod && order.PaymentStatus != PaymentStatus.Paid)
            {
                order.PaymentStatus = PaymentStatus.Paid;
                codPaymentMarkedPaid = true;

                if (!order.Payments.Any(p => p.Method == PaymentMethod.Cod && p.Status == PaymentStatus.Paid))
                {
                    var payment = new Payment
                    {
                        PaymentId = Guid.NewGuid(),
                        OrderId = order.OrderId,
                        Method = PaymentMethod.Cod,
                        Status = PaymentStatus.Paid,
                        Amount = order.TotalAmount,
                        TransactionCode = $"COD-{order.OrderNumber}-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}",
                        ProviderResponse = "Đánh dấu thanh toán COD bởi quản trị viên",
                        PaidAt = DateTimeOffset.UtcNow,
                        CreatedAt = DateTimeOffset.UtcNow,
                        CreatedBy = adminId.Value
                    };

                    await _context.Payments.AddAsync(payment);
                }
            }
        }
        else if (order.Status != OrderStatus.Completed)
        {
            order.CompletedAt = null;
        }

        var history = new OrderStatusHistory
        {
            OrderStatusHistoryId = Guid.NewGuid(),
            OrderId = order.OrderId,
            FromStatus = previousStatus,
            ToStatus = order.Status,
            ChangedBy = adminId.Value,
            Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = adminId.Value
        };
        _context.OrderStatusHistories.Add(history);

        if (order.Status == OrderStatus.Cancelled)
        {
            await HandleCancellationAsync(order, adminId.Value, input.Note);
        }
        else if (order.PaymentStatus == PaymentStatus.Paid && order.Status >= OrderStatus.Confirmed && !order.IsInvoiceSent)
        {
            await EnsureInvoiceAsync(order);
        }

        await _context.UserActivities.AddAsync(new UserActivity
        {
            UserActivityId = Guid.NewGuid(),
            UserId = adminId.Value,
            Action = "AdminOrderStatusChange",
            MetadataJson = JsonSerializer.Serialize(new
            {
                order.OrderId,
                order.OrderNumber,
                PreviousStatus = previousStatus.ToString(),
                CurrentStatus = order.Status.ToString(),
                input.Note,
                PaymentStatusChanged = codPaymentMarkedPaid
            }),
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = adminId.Value,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers.UserAgent.ToString()
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        var customerEmail = order.ShippingEmail;
        if (!string.IsNullOrWhiteSpace(customerEmail))
        {
            await SendStatusChangeEmailAsync(order, previousStatus, input.Note);
        }

        TempData["OrderSuccess"] = "Đã cập nhật trạng thái đơn hàng.";
        return DetermineReturnUrl(input.ReturnUrl, input.OrderId);
    }

    [HttpGet]
    public async Task<IActionResult> Invoice(Guid id)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == id && !o.IsDeleted);

        if (order == null)
        {
            return NotFound();
        }

        var invoice = await _invoiceService.GenerateInvoiceAsync(order);

        if (!order.IsInvoiceSent)
        {
            await _invoiceService.SendInvoiceEmailAsync(order, invoice);
            order.IsInvoiceSent = true;
            order.UpdatedAt = DateTimeOffset.UtcNow;
            var adminId = User.GetUserId();
            if (adminId.HasValue)
            {
                order.UpdatedBy = adminId.Value;
            }
            await _context.SaveChangesAsync();
        }

        return File(invoice.Content, "application/pdf", invoice.FileName);
    }

    private async Task HandleCancellationAsync(Order order, Guid adminId, string? note)
    {
        var shouldCancelInvoice = order.PaymentMethod == PaymentMethod.VnPay
                                   && order.PaymentStatus == PaymentStatus.Paid
                                   && order.IsInvoiceSent;

        var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId);

        foreach (var item in order.Items)
        {
            if (products.TryGetValue(item.ProductId, out var product))
            {
                product.StockQty += item.Quantity;
                product.UpdatedAt = DateTimeOffset.UtcNow;
                product.UpdatedBy = adminId;
                if (product.StockQty > 0)
                {
                    product.AvailabilityStatus = ProductAvailabilityStatus.InStock;
                }
            }
        }

        if (shouldCancelInvoice)
        {
            order.IsInvoiceSent = false;
            var invoicePath = _invoiceService.GetInvoiceFilePath(order.OrderNumber);
            _invoiceService.DeleteInvoiceIfExists(invoicePath);
            await _invoiceService.SendInvoiceCancellationEmailAsync(order);
        }

        await _context.OrderSupportTickets.AddAsync(new OrderSupportTicket
        {
            OrderSupportTicketId = Guid.NewGuid(),
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            UserId = order.UserId,
            TicketType = OrderTicketType.Cancellation,
            Subject = $"Hủy đơn hàng #{order.OrderNumber} bởi quản trị viên",
            Description = string.IsNullOrWhiteSpace(note)
                ? "Quản trị viên đã hủy đơn hàng."
                : note.Trim(),
            Status = "Closed",
            Response = "Đã xử lý bởi quản trị viên",
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = adminId,
            ClosedAt = DateTimeOffset.UtcNow
        });
    }

    private async Task EnsureInvoiceAsync(Order order)
    {
        var invoice = await _invoiceService.GenerateInvoiceAsync(order);
        await _invoiceService.SendInvoiceEmailAsync(order, invoice);
        order.IsInvoiceSent = true;
    }

    private async Task SendStatusChangeEmailAsync(Order order, OrderStatus previousStatus, string? note)
    {
        try
        {
            var subject = $"Cập nhật trạng thái đơn hàng #{order.OrderNumber}";
            var body = BuildStatusChangeEmailBody(order, previousStatus, note);
            await _emailSender.SendEmailAsync(order.ShippingEmail, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không thể gửi email thông báo trạng thái đơn {OrderNumber}", order.OrderNumber);
        }
    }

    private static string BuildStatusChangeEmailBody(Order order, OrderStatus previousStatus, string? note)
    {
        var statusLabel = GetStatusInfo(order.Status).Label;
        var prevLabel = GetStatusInfo(previousStatus).Label;
        var noteContent = string.IsNullOrWhiteSpace(note) ? string.Empty : $"<p><strong>Ghi chú:</strong> {note}</p>";

        return $@"
<p>Xin chào {order.ShippingName},</p>
<p>Đơn hàng <strong>#{order.OrderNumber}</strong> của bạn vừa được cập nhật trạng thái từ <strong>{prevLabel}</strong> sang <strong>{statusLabel}</strong>.</p>
{noteContent}
<p>Nếu bạn cần hỗ trợ thêm, vui lòng liên hệ TVS Computer.</p>
<p>Trân trọng,<br/>TVS Computer</p>";
    }

    private static AdminOrderListItemViewModel MapToListItem(Order order)
    {
        var statusInfo = GetStatusInfo(order.Status);
        var paymentInfo = GetPaymentStatusInfo(order.PaymentStatus);
        var paymentMethodLabel = GetPaymentMethodLabel(order.PaymentMethod);
        var items = order.Items
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new OrderProductSummary(
                i.ProductName,
                string.IsNullOrWhiteSpace(i.ProductThumbnail) ? "/uploads/products/placeholder.svg" : i.ProductThumbnail,
                i.Quantity))
            .ToList();

        var statusOptions = GetStatusOptions(order);

        return new AdminOrderListItemViewModel
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            CreatedAt = order.CreatedAt,
            CustomerName = string.IsNullOrWhiteSpace(order.ShippingName) ? order.User?.FullName ?? "Khách hàng" : order.ShippingName,
            CustomerEmail = string.IsNullOrWhiteSpace(order.ShippingEmail) ? order.User?.Email ?? string.Empty : order.ShippingEmail,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            StatusLabel = statusInfo.Label,
            StatusBadgeClass = statusInfo.BadgeClass,
            PaymentStatus = order.PaymentStatus,
            PaymentStatusLabel = paymentInfo.Label,
            PaymentStatusBadgeClass = paymentInfo.BadgeClass,
            PaymentMethod = order.PaymentMethod,
            PaymentMethodLabel = paymentMethodLabel,
            PromotionCode = order.AppliedPromotionCode,
            Products = items,
            CanChangeStatus = statusOptions.Any(),
            StatusOptions = statusOptions
        };
    }

    private AdminOrderDetailViewModel MapToDetail(
        Order order,
        IReadOnlyCollection<OrderSupportTicket> tickets,
        IReadOnlyDictionary<Guid, string> adminLookup)
    {
        var statusInfo = GetStatusInfo(order.Status);
        var paymentInfo = GetPaymentStatusInfo(order.PaymentStatus);
        var paymentMethodLabel = GetPaymentMethodLabel(order.PaymentMethod);

        var items = order.Items
            .OrderBy(i => i.ProductName)
            .Select(i => new AdminOrderItemDetailViewModel
            {
                ProductName = i.ProductName,
                ThumbnailUrl = string.IsNullOrWhiteSpace(i.ProductThumbnail) ? "/uploads/products/placeholder.svg" : i.ProductThumbnail,
                ProductSku = i.ProductSku,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            })
            .ToList();

        var timeline = BuildTimeline(order);

        var histories = order.StatusHistories
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => new AdminOrderStatusHistoryViewModel
            {
                FromStatus = h.FromStatus,
                FromStatusLabel = GetStatusInfo(h.FromStatus).Label,
                ToStatus = h.ToStatus,
                ToStatusLabel = GetStatusInfo(h.ToStatus).Label,
                ChangedAt = h.CreatedAt,
                ChangedBy = adminLookup.TryGetValue(h.ChangedBy, out var adminName) ? adminName : "Quản trị viên",
                Note = h.Note
            })
            .ToList();

        var payments = order.Payments
            .OrderByDescending(p => p.CreatedAt)
            .Select(p =>
            {
                var paymentStatusInfo = GetPaymentStatusInfo(p.Status);
                return new AdminOrderPaymentLogViewModel
                {
                    Method = GetPaymentMethodLabel(p.Method),
                    Status = paymentStatusInfo.Label,
                    StatusBadgeClass = paymentStatusInfo.BadgeClass,
                    Amount = p.Amount,
                    TransactionCode = p.TransactionCode,
                    PaidAt = p.PaidAt,
                    ProviderResponse = p.ProviderResponse
                };
            })
            .ToList();

        var support = tickets
            .Select(t => new AdminOrderSupportTicketViewModel
            {
                TicketId = t.OrderSupportTicketId,
                TicketType = t.TicketType == OrderTicketType.Cancellation ? "Yêu cầu hủy" : "Hỗ trợ",
                Subject = t.Subject,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                ClosedAt = t.ClosedAt,
                Description = t.Description,
                Response = t.Response
            })
            .ToList();

        var statusOptions = GetStatusOptions(order);

        return new AdminOrderDetailViewModel
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            CreatedAt = order.CreatedAt,
            Status = order.Status,
            StatusLabel = statusInfo.Label,
            StatusBadgeClass = statusInfo.BadgeClass,
            PaymentStatus = order.PaymentStatus,
            PaymentStatusLabel = paymentInfo.Label,
            PaymentStatusBadgeClass = paymentInfo.BadgeClass,
            PaymentMethod = order.PaymentMethod,
            PaymentMethodLabel = paymentMethodLabel,
            IsInvoiceSent = order.IsInvoiceSent,
            CanDownloadInvoice = order.PaymentStatus == PaymentStatus.Paid && order.Status >= OrderStatus.Confirmed && order.Status != OrderStatus.Cancelled,
            Subtotal = order.SubTotal,
            ShippingFee = order.ShippingFee,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            AppliedPromotionCode = order.AppliedPromotionCode,
            AppliedPromotionName = order.AppliedPromotionName,
            ShippingName = order.ShippingName,
            ShippingPhone = order.ShippingPhone,
            ShippingEmail = order.ShippingEmail,
            ShippingAddress = BuildFullAddress(order),
            Note = order.Note,
            CustomerName = string.IsNullOrWhiteSpace(order.User?.FullName) ? order.ShippingName : order.User!.FullName,
            CustomerEmail = order.User?.Email ?? order.ShippingEmail,
            CustomerPhone = order.User?.PhoneNumber,
            Items = items,
            Timeline = timeline,
            StatusHistories = histories,
            Payments = payments,
            SupportTickets = support,
            CanChangeStatus = statusOptions.Any(),
            StatusOptions = statusOptions
        };
    }

    private static string BuildFullAddress(Order order)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(order.ShippingAddress)) parts.Add(order.ShippingAddress);
        if (!string.IsNullOrWhiteSpace(order.ShippingWard)) parts.Add(order.ShippingWard);
        if (!string.IsNullOrWhiteSpace(order.ShippingDistrict)) parts.Add(order.ShippingDistrict);
        if (!string.IsNullOrWhiteSpace(order.ShippingProvince)) parts.Add(order.ShippingProvince);
        return string.Join(", ", parts);
    }

    private static IReadOnlyList<AdminOrderStatusOptionViewModel> GetStatusOptions(Order order)
    {
        var transitions = new Dictionary<OrderStatus, OrderStatus[]>
        {
            { OrderStatus.Pending, new[] { OrderStatus.Confirmed } },
            { OrderStatus.Confirmed, new[] { OrderStatus.Preparing } },
            { OrderStatus.Preparing, new[] { OrderStatus.Shipping } },
            { OrderStatus.Shipping, new[] { OrderStatus.Delivered } },
            { OrderStatus.Delivered, new[] { OrderStatus.Completed } },
            { OrderStatus.Completed, Array.Empty<OrderStatus>() },
            { OrderStatus.Cancelled, Array.Empty<OrderStatus>() }
        };

        var options = new List<AdminOrderStatusOptionViewModel>();
        if (transitions.TryGetValue(order.Status, out var allowed))
        {
            foreach (var next in allowed)
            {
                options.Add(new AdminOrderStatusOptionViewModel
                {
                    Value = next,
                    Label = GetStatusInfo(next).Label,
                    Description = DescribeTransition(next),
                    RequiresNote = false,
                    IsDanger = false,
                    IsSuccess = next == OrderStatus.Completed
                });
            }
        }

        var canCancel = order.Status != OrderStatus.Cancelled && order.Status != OrderStatus.Completed;
        if (canCancel)
        {
            var canCancelCodPaid = order.PaymentMethod == PaymentMethod.Cod && order.PaymentStatus == PaymentStatus.Paid;
            if (!canCancelCodPaid)
            {
                options.Add(new AdminOrderStatusOptionViewModel
                {
                    Value = OrderStatus.Cancelled,
                    Label = GetStatusInfo(OrderStatus.Cancelled).Label,
                    Description = "Hủy đơn hàng và khôi phục tồn kho (yêu cầu ghi chú).",
                    RequiresNote = true,
                    IsDanger = true,
                    IsSuccess = false
                });
            }
        }

        return options;
    }

    private static string DescribeTransition(OrderStatus nextStatus) => nextStatus switch
    {
        OrderStatus.Confirmed => "Xác nhận đơn hàng và chuyển sang chuẩn bị.",
        OrderStatus.Preparing => "Đánh dấu đang chuẩn bị hàng.",
        OrderStatus.Shipping => "Bàn giao cho đơn vị vận chuyển.",
        OrderStatus.Delivered => "Đánh dấu đã giao cho khách hàng.",
        OrderStatus.Completed => "Hoàn tất đơn hàng (đã nhận hàng & thanh toán).",
        _ => "Cập nhật trạng thái đơn hàng."
    };

    private static IReadOnlyList<AdminOrderTimelineItemViewModel> BuildTimeline(Order order)
    {
        var steps = new (OrderStatus Status, string Title, string Description)[]
        {
            (OrderStatus.Pending, "Chờ xác nhận", "Đơn hàng chờ nhân viên duyệt"),
            (OrderStatus.Confirmed, "Đã xác nhận", "Đơn hàng đã được xác nhận"),
            (OrderStatus.Preparing, "Đang chuẩn bị", "Đơn đang được đóng gói"),
            (OrderStatus.Shipping, "Đang giao", "Đã bàn giao cho đơn vị vận chuyển"),
            (OrderStatus.Delivered, "Đã giao", "Khách đã nhận hàng"),
            (OrderStatus.Completed, "Hoàn tất", "Đơn hàng hoàn tất"),
            (OrderStatus.Cancelled, "Đã hủy", "Đơn hàng đã bị hủy")
        };

        var historyLookup = order.StatusHistories
            .OrderBy(h => h.CreatedAt)
            .GroupBy(h => h.ToStatus)
            .ToDictionary(g => g.Key, g => g.Last());

        var isCancelledFlow = order.Status == OrderStatus.Cancelled;

        var timeline = new List<AdminOrderTimelineItemViewModel>();
        foreach (var step in steps)
        {
            if (step.Status == OrderStatus.Cancelled && !isCancelledFlow && !historyLookup.ContainsKey(OrderStatus.Cancelled))
            {
                continue;
            }

            var record = historyLookup.TryGetValue(step.Status, out var value) ? value : null;
            var isCompleted = step.Status == OrderStatus.Cancelled
                ? isCancelledFlow
                : order.Status >= step.Status && !isCancelledFlow;

            timeline.Add(new AdminOrderTimelineItemViewModel
            {
                Status = step.Status,
                Title = step.Title,
                Description = step.Description,
                Timestamp = record?.CreatedAt,
                IsCompleted = isCompleted,
                IsCurrent = order.Status == step.Status
            });
        }

        return timeline;
    }

    private static AdminOrderStatusCounter[] BuildStatusCounters(
        IEnumerable<(OrderStatus Status, int Count)> statusCounts,
        OrderStatus? activeStatus,
        int totalItems)
    {
        var counts = statusCounts.ToDictionary(k => k.Status, v => v.Count);

        var counters = new List<AdminOrderStatusCounter>
        {
            new()
            {
                Key = "all",
                Label = "Tất cả",
                Status = null,
                Count = totalItems,
                IsActive = !activeStatus.HasValue
            }
        };

        foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
        {
            var info = GetStatusInfo(status);
            counters.Add(new AdminOrderStatusCounter
            {
                Key = status.ToString(),
                Label = info.Label,
                Status = status,
                Count = counts.TryGetValue(status, out var value) ? value : 0,
                IsActive = activeStatus == status
            });
        }

        return counters.ToArray();
    }

    private static (string Label, string BadgeClass) GetStatusInfo(OrderStatus status) => status switch
    {
        OrderStatus.Pending => ("Chờ xác nhận", "bg-amber-100 text-amber-700"),
        OrderStatus.Confirmed => ("Đã xác nhận", "bg-blue-100 text-blue-700"),
        OrderStatus.Preparing => ("Đang chuẩn bị", "bg-indigo-100 text-indigo-700"),
        OrderStatus.Shipping => ("Đang giao", "bg-cyan-100 text-cyan-700"),
        OrderStatus.Delivered => ("Đã giao", "bg-emerald-100 text-emerald-700"),
        OrderStatus.Completed => ("Hoàn tất", "bg-green-100 text-green-700"),
        OrderStatus.Cancelled => ("Đã hủy", "bg-rose-100 text-rose-700"),
        _ => ("Đang xử lý", "bg-slate-100 text-slate-600")
    };

    private static (string Label, string BadgeClass) GetPaymentStatusInfo(PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => ("Chưa thanh toán", "bg-amber-100 text-amber-700"),
        PaymentStatus.Paid => ("Đã thanh toán", "bg-green-100 text-green-700"),
        PaymentStatus.Failed => ("Thất bại", "bg-rose-100 text-rose-700"),
        PaymentStatus.Refunded => ("Đã hoàn tiền", "bg-blue-100 text-blue-700"),
        _ => ("Đang xử lý", "bg-slate-100 text-slate-600")
    };

    private static string GetPaymentMethodLabel(PaymentMethod method) => method switch
    {
        PaymentMethod.Cod => "COD",
        PaymentMethod.VnPay => "VNPay",
        _ => "Không xác định"
    };

    private IActionResult DetermineReturnUrl(string? returnUrl, Guid orderId)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Detail), new { id = orderId });
    }
}

