using SenswiseCaseAPI.Infrastructure.Database.Context;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;

namespace SenswiseCaseAPI.Infrastructure.Database.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        public UserDbContext Context { get; }
        public IUserRepository UserRepository { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
