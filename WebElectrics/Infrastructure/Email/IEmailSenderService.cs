using System.Threading.Tasks;

namespace WebElectrics.Infrastructure.Email;

public interface IEmailSenderService
{
    Task SendEmailAsync(string email, string subject, string htmlMessage, IReadOnlyCollection<EmailAttachment>? attachments = null);
}

