using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using UsersApp.Data;

namespace UsersApp.Pages.Auth;

public class RegisterModel(AppDatabase database, PasswordHasher<Account> hasher) : AppPage
{
    [BindProperty]
    [Required(ErrorMessage = "Enter your name")]
    [StringLength(100)]
    public string Name { get; set; } = "";

    [BindProperty]
    [Required(ErrorMessage = "Enter your email")]
    [EmailAddress(ErrorMessage = "This is not a valid email")]
    [StringLength(254)]
    public string Email { get; set; } = "";

    // a single space is a password too so it must not turn into null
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
        var account = CreateAccount();
        database.Accounts.Add(account);
        try
        {
            await database.SaveChangesAsync();
        }
        catch (DbUpdateException error) when (IsEmailTaken(error))
        {
            ModelState.AddModelError("Email", "This email is already registered");
            return Page();
        }
        ShowSuccess("You are registered and can sign in.");
        return RedirectToPage("/Auth/Login");
    }

    private Account CreateAccount()
    {
        var account = new Account();
        account.Name = Name.Trim();
        account.Email = Email.Trim();
        account.PasswordHash = hasher.HashPassword(account, Password);
        return account;
    }

    // the unique index in the database refused the email
    private static bool IsEmailTaken(DbUpdateException error)
    {
        var databaseError = error.InnerException as PostgresException;
        return databaseError != null && databaseError.SqlState == PostgresErrorCodes.UniqueViolation;
    }
}
