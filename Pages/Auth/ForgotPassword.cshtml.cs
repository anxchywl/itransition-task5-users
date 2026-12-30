using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;
using UsersApp.Mail;
using UsersApp.Security;

namespace UsersApp.Pages.Auth;

public class ForgotPasswordModel(AppDatabase database, LinkTokens tokens, AccountMail mail) : AppPage
{
    [BindProperty]
    [Required(ErrorMessage = "Enter your email")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var email = Email.Trim();
        var account = await database.Accounts.SingleOrDefaultAsync(saved => saved.Email == email);
        if (account != null)
        {
            SendResetLink(account);
        }
        // same answer for unknown emails so nobody can probe who is registered
        ShowSuccess("If this email is registered, a reset link is on its way.");
        return RedirectToPage("/Auth/Login");
    }

    private void SendResetLink(Account account)
    {
        // the hash changes with the password so the link works once
        var token = tokens.Create(account.PasswordHash);
        var link = Url.PageLink("/Auth/ResetPassword", values: new { token });
        mail.SendResetLink(account, link);
    }
}
