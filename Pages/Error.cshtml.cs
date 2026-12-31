using System.Data.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace UsersApp.Pages;

[IgnoreAntiforgeryToken]
public class ErrorModel : AppPage
{
    public string Message { get; set; } = "";

    public void OnGet(int code)
    {
        SetMessage(code);
    }

    // a failed form request comes here as post
    public void OnPost(int code)
    {
        SetMessage(code);
    }

    private void SetMessage(int code)
    {
        if (IsDatabaseError())
        {
            Message = "The database is not available, try again in a minute.";
        }
        else if (code == 400)
        {
            Message = "The form is out of date, open the page again and repeat.";
        }
        else if (code == 404)
        {
            Message = "This page does not exist.";
        }
        else
        {
            Message = "The server could not finish the request, try again later.";
        }
    }

    private bool IsDatabaseError()
    {
        var feature = HttpContext.Features.Get<IExceptionHandlerFeature>();
        if (feature == null)
        {
            return false;
        }
        return feature.Error is DbException || feature.Error.InnerException is DbException;
    }
}
