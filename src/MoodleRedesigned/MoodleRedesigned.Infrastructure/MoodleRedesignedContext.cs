using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoodleRedesigned.Domain.Seed;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Infrastructure;

public class MoodleRedesignedContext : IdentityDbContext<AppUser, AppUserRole, Guid>, IUnitOfWork
{
    public MoodleRedesignedContext(DbContextOptions<MoodleRedesignedContext> options) : base(options)
    {
    }

}