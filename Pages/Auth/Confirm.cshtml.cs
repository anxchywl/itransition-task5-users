using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;
using UsersApp.Security;

namespace UsersApp.Pages.Auth;

public class ConfirmModel(AppDatabase database, LinkTokens tokens) : AppPage
{
    public async Task<IActionResult> OnGetAsync(string token = "")
    {
        var email = tokens.Read(token);
        var updated = await database.Accounts
            .Where(account => account.Email == email)
            .ExecuteUpdateAsync(update => update.SetProperty(account => account.IsVerified, true));
        if (updated == 1)
        {
            ShowSuccess("Your email is confirmed.");
        }
        else
        {
            ShowError("This confirmation link is wrong or out of date.");
        }
        return RedirectToPage("/Index");
    }
}
