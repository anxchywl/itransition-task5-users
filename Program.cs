using System.Threading.Channels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;
using UsersApp.Mail;
using UsersApp.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDatabase>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));
builder.Services.AddDataProtection().PersistKeysToDbContext<AppDatabase>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/Auth/Login");
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("Mail"));
builder.Services.AddSingleton(Channel.CreateUnbounded<Letter>());
builder.Services.AddSingleton<AccountMail>();
builder.Services.AddHostedService<MailSender>();
builder.Services.AddSingleton<LinkTokens>();
builder.Services.AddSingleton<PasswordHasher<Account>>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AppDatabase>();
    database.Database.Migrate();
}

app.UseExceptionHandler("/Error");
app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AccountGuard>();
app.MapStaticAssets();
app.MapRazorPages();
app.Run();
