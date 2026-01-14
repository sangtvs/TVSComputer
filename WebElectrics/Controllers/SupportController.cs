using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebElectrics.Data;
using WebElectrics.Domain.Entities;
using WebElectrics.Domain.Enums;
using WebElectrics.Extensions;
using WebElectrics.Infrastructure.Email;
using WebElectrics.Models.Support;

namespace WebElectrics.Controllers;

public class SupportController : Controller
{
    private readonly ShopDbContext _context;
    private readonly ILogger<SupportController> _logger;
    private readonly IEmailSenderService _emailSender;

    public SupportController(ShopDbContext context, ILogger<SupportController> logger, IEmailSenderService emailSender)
    {
        _context = context;
        _logger = logger;
        _emailSender = emailSender;
    }

    [HttpGet("/support")]
    public async Task<IActionResult> Index()
    {
        var model = new SupportViewModel
        {
            Faqs = SupportContent.GetFaqs(),
            Contact = new SupportContactViewModel()
        };
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.GetUserId();
            if (userId.HasValue)
            {
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == userId.Value);

                if (user != null)
                {
                    model.Contact.FullName = user.FullName ?? string.Empty;
                    model.Contact.Email = user.Email ?? string.Empty;
                }
            }
        }

        return View(model);
    }

    [Authorize]
    [HttpPost("/support")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(SupportViewModel model)
    {
        model.Faqs = SupportContent.GetFaqs();

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var userId = User.GetUserId();
        Guid? orderId = null;
        string orderNumber = string.Empty;

        if (!string.IsNullOrWhiteSpace(model.Contact.OrderNumber))
        {
            orderNumber = model.Contact.OrderNumber.Trim();
            var order = await _context.Orders.AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);
            if (order != null)
            {
                orderId = order.OrderId;
            }
        }

        var ticket = new OrderSupportTicket
        {
            OrderSupportTicketId = Guid.NewGuid(),
            OrderId = orderId,
            OrderNumber = orderNumber,
            UserId = userId,
            TicketType = OrderTicketType.Support,
            Subject = model.Contact.Subject.Trim(),
            Description = model.Contact.Description.Trim(),
            Status = "Open",
            CreatedAt = DateTimeOffset.UtcNow,
            CreatedBy = userId
        };

        await _context.OrderSupportTickets.AddAsync(ticket);
        await _context.SaveChangesAsync();

        await _emailSender.SendEmailAsync(
            model.Contact.Email,
            $"TVS Computer đã nhận yêu cầu hỗ trợ \"{model.Contact.Subject}\"",
            BuildSupportConfirmationEmail(model.Contact, ticket));

        _logger.LogInformation("Support request ticket {TicketId} created by {Email}", ticket.OrderSupportTicketId, model.Contact.Email);

        TempData["SupportSuccess"] = "Yêu cầu của bạn đã được ghi nhận. Chúng tôi sẽ liên hệ lại trong thời gian sớm nhất.";
        return RedirectToAction(nameof(Index));
    }

    private static string BuildSupportConfirmationEmail(SupportContactViewModel contact, OrderSupportTicket ticket)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"<p>Xin chào {contact.FullName},</p>");
        sb.AppendLine("<p>TVS Computer đã ghi nhận yêu cầu hỗ trợ của bạn với thông tin như sau:</p>");
        sb.AppendLine($"<p><strong>Tiêu đề:</strong> {System.Net.WebUtility.HtmlEncode(contact.Subject)}</p>");
        sb.AppendLine($"<p><strong>Loại yêu cầu:</strong> {System.Net.WebUtility.HtmlEncode(contact.Topic)}</p>");
        if (!string.IsNullOrWhiteSpace(contact.OrderNumber))
        {
            sb.AppendLine($"<p><strong>Mã đơn hàng:</strong> {System.Net.WebUtility.HtmlEncode(contact.OrderNumber)}</p>");
        }
        sb.AppendLine($"<p><strong>Mô tả:</strong><br/>{System.Net.WebUtility.HtmlEncode(contact.Description).Replace("\n", "<br/>")}</p>");
        sb.AppendLine("<p>Nhân viên của chúng tôi sẽ liên hệ lại với bạn trong vòng 12 giờ làm việc.</p>");
        sb.AppendLine("<p>Trân trọng,<br/>Đội ngũ TVS Computer</p>");
        return sb.ToString();
    }
}

