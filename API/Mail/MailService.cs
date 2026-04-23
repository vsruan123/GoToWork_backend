using DocumentFormat.OpenXml.Spreadsheet;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Hosting.Server;
using MimeKit;

namespace API.Mail;

public class MailService : IMailService
{
    private readonly string _server;
    private readonly int _port;
    private readonly string _mail;
    private readonly string _pass;
    private readonly SmtpClient _client;
    private readonly MailboxAddress _fromMail;

    public MailService(string server, int port, string mail, string pass)
    {
        _server = server;
        _port = port;
        _mail = mail;
        _pass = pass;
        _client = new SmtpClient();
        _fromMail = new MailboxAddress("Сервис отчетов", _mail);
    }

    public async Task Connect()
    {
        await _client.ConnectAsync(_server, _port, true);
        await _client.AuthenticateAsync(_mail, _pass);
    }

    public async Task Disconnect()
    {
        await _client.DisconnectAsync(true);
    }

    public async Task Send(string toMail, string subject, byte[] file, string filename)
    {
        await Connect();
        MimeMessage message = new MimeMessage();
        message.From.Add(_fromMail);
        message.To.Add(new MailboxAddress(null, toMail));
        message.Subject = subject;
        var builder = new BodyBuilder();
        builder.Attachments.Add(filename, file);
        message.Body = builder.ToMessageBody();
        await _client.SendAsync(message);
        await Disconnect();
    }
}
