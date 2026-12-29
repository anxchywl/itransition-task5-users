using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace UsersApp.Data;

public class AppDatabase(DbContextOptions<AppDatabase> options) : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<Account> Accounts { get; set; }

    // keys that sign cookies and mail links, kept here to survive a restart
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // citext compares text without case so A@b.c equals a@b.c
        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.Entity<Account>().Property(account => account.Email).HasColumnType("citext");
        modelBuilder.Entity<Account>().HasIndex(account => account.Email).IsUnique();
    }
}
