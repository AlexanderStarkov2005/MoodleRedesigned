using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoodleRedesigned.Domain.Seed;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Infrastructure;

public class MoodleRedesignedContext : IdentityDbContext<AppUser, AppUserRole, Guid>, IUnitOfWork
{
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<QrLoginToken> QrLoginTokens => Set<QrLoginToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<UserSession>().HasIndex(x => x.RefreshTokenHash).IsUnique();
        builder.Entity<UserSession>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<QrLoginToken>().HasIndex(x => x.TokenHash).IsUnique();
        builder.Entity<QrLoginToken>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public MoodleRedesignedContext(DbContextOptions<MoodleRedesignedContext> options) : base(options)
    {
    }
}