using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Infrastructure.Database.Repositories.Common;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
    }
}
