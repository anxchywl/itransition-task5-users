using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UsersApp.Pages;

// status messages that survive one redirect
public abstract class AppPage : PageModel
{
    protected void ShowSuccess(string text)
    {
        TempData["Success"] = text;
    }

    protected void ShowError(string text)
    {
        TempData["Error"] = text;
    }
}
