using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;

namespace UsersApp.Security;

// runs before every protected page and lets in only existing accounts that are not blocked
public class AccountGuard(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, AppDatabase database)
    {
        if (IsProtected(context) && !await MarkSeenAsync(context.User, database))
        {
            await context.SignOutAsync();
            context.Response.Redirect("/Auth/Login?ended=true");
            return;
        }
        await next(context);
    }

    // protected pages have the Authorize attribute
    private static bool IsProtected(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        return endpoint != null && endpoint.Metadata.GetMetadata<IAuthorizeData>() != null;
    }

    // one query checks the account and saves the visit time, no updated row means no access
    private static async Task<bool> MarkSeenAsync(ClaimsPrincipal user, AppDatabase database)
    {
        var id = int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var updated = await database.Accounts
            .Where(account => account.Id == id && !account.IsBlocked)
            .ExecuteUpdateAsync(update => update.SetProperty(account => account.LastSeen, DateTime.UtcNow));
        return updated == 1;
    }
}
