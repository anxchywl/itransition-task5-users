using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using UsersApp.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDatabase>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));
builder.Services.AddDataProtection().PersistKeysToDbContext<AppDatabase>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AppDatabase>();
    database.Database.Migrate();
}

app.UseRouting();
app.MapStaticAssets();
app.MapRazorPages();
app.Run();
