using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Models.Admin.Common;
using WebElectrics.Models.Admin.Support;

namespace WebElectrics.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SupportController : Controller
{
    private readonly ShopDbContext _context;
    private readonly IEmailSenderService _emailSender;
    private readonly ILogger<SupportController> _logger;
    private const int PageSize = 10;

    public SupportController(ShopDbContext context, IEmailSenderService emailSender, ILogger<SupportController> logger)
    {
        _context = context;
        _emailSender = emailSender;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string status = AdminSupportTicketStatuses.All, OrderTicketType? ticketType = null, TicketPriority? priority = null, int page = 1)
    {
        ViewData["Title"] = "Ticket hỗ trợ";
        ViewData["Breadcrumb"] = "Hỗ trợ";

        page = Math.Max(1, page);
        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? AdminSupportTicketStatuses.All : status.Trim();

        IQueryable<OrderSupportTicket> query = _context.OrderSupportTickets
            .AsNoTracking()
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(t =>
                t.OrderNumber.Contains(keyword) ||
                t.Subject.Contains(keyword) ||
                (t.User != null && ((t.User.FullName != null && t.User.FullName.Contains(keyword)) || (t.User.Email != null && t.User.Email.Contains(keyword)))));
        }

        if (!string.Equals(normalizedStatus, AdminSupportTicketStatuses.All, StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(t => t.Status == normalizedStatus);
        }

        if (ticketType.HasValue)
        {
            query = query.Where(t => t.TicketType == ticketType.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(t => t.Priority == priority.Value);
        }

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        var tickets = await query
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var listItems = tickets.Select(t => new AdminSupportListItemViewModel
        {
            TicketId = t.OrderSupportTicketId,
            OrderNumber = t.OrderNumber,
            Subject = t.Subject,
            CustomerName = t.User?.FullName ?? "Khách hàng",
            CustomerEmail = t.User?.Email ?? string.Empty,
            Status = t.Status,
            TicketType = t.TicketType,
            Priority = t.Priority,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        }).ToList();

        var summaryQuery = _context.OrderSupportTickets.AsNoTracking();
        var summary = new AdminSupportSummaryViewModel
        {
            TotalTickets = await summaryQuery.CountAsync(),
            OpenTickets = await summaryQuery.CountAsync(t => t.Status == AdminSupportTicketStatuses.Open),
            InProgressTickets = await summaryQuery.CountAsync(t => t.Status == AdminSupportTicketStatuses.InProgress),
            ClosedTickets = await summaryQuery.CountAsync(t => t.Status == AdminSupportTicketStatuses.Closed)
        };

        var filterViewModel = new AdminSupportFilterViewModel
        {
            Search = search,
            Status = normalizedStatus,
            TicketType = ticketType,
            Priority = priority,
            StatusOptions = AdminSupportTicketStatuses.Options.Select(option => new SelectListItem
            {
                Value = option.Value,
                Text = option.Label,
                Selected = option.Value == normalizedStatus
            }).ToList(),
            TypeOptions = Enum.GetValues(typeof(OrderTicketType)).Cast<OrderTicketType>()
                .Select(value => new SelectListItem
                {
                    Value = value.ToString(),
                    Text = value == OrderTicketType.Cancellation ? "Huỷ đơn" : "Hỗ trợ",
                    Selected = ticketType.HasValue && ticketType.Value == value
                })
                .Prepend(new SelectListItem { Value = string.Empty, Text = "Tất cả loại", Selected = !ticketType.HasValue })
                .ToList(),
            PriorityOptions = Enum.GetValues(typeof(TicketPriority)).Cast<TicketPriority>()
                .Select(value => new SelectListItem
                {
                    Value = value.ToString(),
                    Text = value switch
                    {
                        TicketPriority.Low => "Thấp",
                        TicketPriority.High => "Cao",
                        _ => "Trung bình"
                    },
                    Selected = priority.HasValue && priority.Value == value
                })
                .Prepend(new SelectListItem { Value = string.Empty, Text = "Tất cả ưu tiên", Selected = !priority.HasValue })
                .ToList()
        };

        var viewModel = new AdminSupportIndexViewModel
        {
            Filters = filterViewModel,
            Tickets = listItems,
            Summary = summary,
            Pagination = new AdminPaginationViewModel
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
        ViewData["Title"] = "Chi tiết ticket";
        ViewData["Breadcrumb"] = "Hỗ trợ";

        var ticket = await _context.OrderSupportTickets
            .AsNoTracking()
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.OrderSupportTicketId == id);

        if (ticket == null)
        {
            return NotFound();
        }

        var detail = new AdminSupportDetailViewModel
        {
            TicketId = ticket.OrderSupportTicketId,
            OrderNumber = ticket.OrderNumber,
            OrderId = ticket.OrderId,
            UserId = ticket.UserId,
            CustomerName = ticket.User?.FullName ?? "Khách hàng",
            CustomerEmail = ticket.User?.Email ?? string.Empty,
            CustomerPhone = ticket.User?.PhoneNumber,
            Status = ticket.Status,
            TicketType = ticket.TicketType,
            Priority = ticket.Priority,
            Subject = ticket.Subject,
            Description = ticket.Description,
            Response = ticket.Response,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            ClosedAt = ticket.ClosedAt
        };

        return View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Respond(Guid id, AdminSupportResponseInputModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Vui lòng nhập nội dung phản hồi hợp lệ.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var ticket = await _context.OrderSupportTickets
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.OrderSupportTicketId == id);

        if (ticket == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy ticket.";
            return RedirectToAction(nameof(Index));
        }

        ticket.Response = model.Response.Trim();
        ticket.Priority = model.Priority;
        ticket.Status = model.CloseTicket ? AdminSupportTicketStatuses.Closed : model.Status;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        ticket.ClosedAt = ticket.Status == AdminSupportTicketStatuses.Closed ? DateTimeOffset.UtcNow : null;

        await _context.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(ticket.User?.Email))
        {
            var subject = $"[WebElectrics] Phản hồi ticket #{ticket.OrderNumber}";
            var body = $"<p>Chào {ticket.User.FullName},</p>" +
                       "<p>Chúng tôi đã phản hồi ticket hỗ trợ của bạn:</p>" +
                       $"<p><strong>Chủ đề:</strong> {ticket.Subject}</p>" +
                       $"<p><strong>Phản hồi:</strong><br/>{ticket.Response}</p>" +
                       "<p>Nếu cần thêm trợ giúp, vui lòng phản hồi lại email này.</p>" +
                       "<p>Trân trọng,<br/>Đội ngũ hỗ trợ WebElectrics</p>";

            try
            {
                await _emailSender.SendEmailAsync(ticket.User.Email, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi gửi email phản hồi ticket {TicketId}", ticket.OrderSupportTicketId);
            }
        }

        TempData["SuccessMessage"] = model.CloseTicket ? "Đã đóng ticket và gửi phản hồi cho khách hàng." : "Đã cập nhật phản hồi cho ticket.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(Guid id)
    {
        var ticket = await _context.OrderSupportTickets.FirstOrDefaultAsync(t => t.OrderSupportTicketId == id);
        if (ticket == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy ticket.";
            return RedirectToAction(nameof(Index));
        }

        ticket.Status = AdminSupportTicketStatuses.InProgress;
        ticket.ClosedAt = null;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã mở lại ticket.";
        return RedirectToAction(nameof(Detail), new { id });
    }
}

