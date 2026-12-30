using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;
using UsersApp.Security;

namespace UsersApp.Pages.Auth;

public class ResetPasswordModel(AppDatabase database, PasswordHasher<Account> hasher, LinkTokens tokens) : AppPage
{
    [BindProperty(SupportsGet = true)]
    public string Token { get; set; } = "";

    [BindProperty]
    [MinLength(1, ErrorMessage = "Enter a password")]
    [DataType(DataType.Password)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Password { get; set; } = "";

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var oldHash = tokens.Read(Token);
        var account = await database.Accounts.SingleOrDefaultAsync(saved => saved.PasswordHash == oldHash);
        if (account == null)
        {
            ShowError("This reset link is wrong, already used or out of date.");
            return RedirectToPage("/Auth/Login");
        }
        account.PasswordHash = hasher.HashPassword(account, Password);
        await database.SaveChangesAsync();
        ShowSuccess("Your password is changed, sign in with the new one.");
        return RedirectToPage("/Auth/Login");
    }
}
