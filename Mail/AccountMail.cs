using System.Threading.Channels;
using UsersApp.Data;

namespace UsersApp.Mail;

// texts of all letters, they go to the queue and MailSender sends them later
public class AccountMail(Channel<Letter> letters)
{
    public void SendConfirmLink(Account account, string? link)
    {
        AddLetter(account, "Confirm your email", $"Open this link to confirm your email\n{link}");
    }

    public void SendResetLink(Account account, string? link)
    {
        AddLetter(account, "Reset your password", $"Open this link to set a new password, it works for one day\n{link}");
    }

    private void AddLetter(Account account, string subject, string text)
    {
        var letter = new Letter();
        letter.To = account.Email;
        letter.Subject = subject;
        letter.Text = $"Hello {account.Name}\n\n{text}";
        letters.Writer.TryWrite(letter);
    }
}
