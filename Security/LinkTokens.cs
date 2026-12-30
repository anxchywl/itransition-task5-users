using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace UsersApp.Security;

// encrypted text for mail links, works for one day
public class LinkTokens(IDataProtectionProvider provider)
{
    private readonly ITimeLimitedDataProtector protector = provider.CreateProtector("links").ToTimeLimitedDataProtector();

    public string Create(string text)
    {
        return protector.Protect(text, TimeSpan.FromDays(1));
    }

    public string? Read(string token)
    {
        try
        {
            return protector.Unprotect(token);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
