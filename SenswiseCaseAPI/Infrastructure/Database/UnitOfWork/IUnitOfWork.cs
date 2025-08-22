using SenswiseCaseAPI.Infrastructure.Database.Context;

namespace SenswiseCaseAPI.Infrastructure.Database.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        public UserDbContext Context { get; }
        Task<int> SaveChangesAsync();
    }
}
