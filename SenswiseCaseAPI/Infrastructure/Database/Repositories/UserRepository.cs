using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Infrastructure.Database.Context;
using SenswiseCaseAPI.Infrastructure.Database.Repositories.Common;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(UserDbContext context) : base(context)
        {
        }
    }
}
