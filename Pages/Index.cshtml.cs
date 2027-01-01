using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;

namespace UsersApp.Pages;

[Authorize]
public class IndexModel(AppDatabase database) : AppPage
{
    public List<Account> Accounts { get; set; } = new List<Account>();

    public async Task OnGetAsync()
    {
        // users who never signed in go last
        Accounts = await database.Accounts
            .OrderBy(account => account.LastSeen == null)
            .ThenByDescending(account => account.LastSeen)
            .ThenBy(account => account.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostBlockAsync(int[] ids)
    {
        var count = await SetBlockedAsync(ids, true);
        return ShowResult(count, "blocked");
    }

    public async Task<IActionResult> OnPostUnblockAsync(int[] ids)
    {
        var count = await SetBlockedAsync(ids, false);
        return ShowResult(count, "unblocked");
    }

    public async Task<IActionResult> OnPostDeleteAsync(int[] ids)
    {
        var count = await database.Accounts
            .Where(account => ids.Contains(account.Id))
            .ExecuteDeleteAsync();
        return ShowResult(count, "deleted");
    }

    public async Task<IActionResult> OnPostDeleteUnverifiedAsync()
    {
        var count = await database.Accounts
            .Where(account => !account.IsVerified && !account.IsBlocked)
            .ExecuteDeleteAsync();
        return ShowResult(count, "deleted");
    }

    private async Task<int> SetBlockedAsync(int[] ids, bool isBlocked)
    {
        return await database.Accounts
            .Where(account => ids.Contains(account.Id))
            .ExecuteUpdateAsync(update => update.SetProperty(account => account.IsBlocked, isBlocked));
    }

    private IActionResult ShowResult(int count, string action)
    {
        if (count > 0)
        {
            ShowSuccess($"{"user".ToQuantity(count)} {action}.");
        }
        else
        {
            ShowError($"No users were {action}, there is nobody to change.");
        }
        return RedirectToPage();
    }
}
