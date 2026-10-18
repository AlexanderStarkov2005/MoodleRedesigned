using MoodleRedesigned.Domain.Seed;
using MoodleRedesigned.Domain.User;

namespace MoodleRedesigned.Infrastructure.Repositories;

public class UserRepository(MoodleRedesignedContext context) : IUserRepository
{
    public IUnitOfWork UnitOfWork => context;
}