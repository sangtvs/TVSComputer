namespace WebElectrics.Infrastructure.Email;

public record EmailAttachment(string FileName, string ContentType, byte[] Content);

