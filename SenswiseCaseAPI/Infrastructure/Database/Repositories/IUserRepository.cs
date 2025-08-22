using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Infrastructure.Database.Repositories.Interface;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
    }
}
