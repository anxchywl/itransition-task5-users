using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;

namespace UsersApp.Pages.Auth;

public class LoginModel(AppDatabase database, PasswordHasher<Account> hasher) : AppPage
{
    [BindProperty]
    [Required(ErrorMessage = "Enter your email")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = "";

    [BindProperty]
    [MinLength(1, ErrorMessage = "Enter your password")]
    [DataType(DataType.Password)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Password { get; set; } = "";

    // true when the guard sent the user here
    public bool Ended { get; set; }

    public void OnGet(bool ended)
    {
        Ended = ended;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        var email = Email.Trim();
        var account = await database.Accounts.SingleOrDefaultAsync(saved => saved.Email == email);
        if (account == null || !IsPasswordCorrect(account))
        {
            ModelState.AddModelError("Password", "Wrong email or password");
            return Page();
        }
        if (account.IsBlocked)
        {
            ModelState.AddModelError("Email", "Your account is blocked");
            return Page();
        }
        await SignInAsync(account);
        return RedirectToPage("/Index");
    }

    private bool IsPasswordCorrect(Account account)
    {
        var result = hasher.VerifyHashedPassword(account, account.PasswordHash, Password);
        return result != PasswordVerificationResult.Failed;
    }

    private async Task SignInAsync(Account account)
    {
        var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()));
        identity.AddClaim(new Claim(ClaimTypes.Name, account.Name));
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
    }
}
