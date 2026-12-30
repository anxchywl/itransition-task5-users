using System.Threading.Channels;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace UsersApp.Mail;

// sends letters in the background so requests never wait for the mail server
public class MailSender(Channel<Letter> letters, IOptions<MailSettings> options, ILogger<MailSender> logger) : BackgroundService
{
    private readonly MailSettings settings = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var letter in letters.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await SendAsync(letter);
            }
            catch (Exception error)
            {
                logger.LogError(error, "Letter was not sent");
            }
        }
    }

    private async Task SendAsync(Letter letter)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(settings.From));
        message.To.Add(MailboxAddress.Parse(letter.To));
        message.Subject = letter.Subject;
        message.Body = new TextPart("plain") { Text = letter.Text };
        using var client = new SmtpClient();
        await client.ConnectAsync(settings.Host, settings.Port);
        if (settings.User != "")
        {
            await client.AuthenticateAsync(settings.User, settings.Password);
        }
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
