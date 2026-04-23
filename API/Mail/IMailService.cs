using MimeKit;

namespace API.Mail;

public interface IMailService
{
    Task Connect();
    Task Send(string toMail, string subject, byte[] file, string filename);
    Task Disconnect();
}
