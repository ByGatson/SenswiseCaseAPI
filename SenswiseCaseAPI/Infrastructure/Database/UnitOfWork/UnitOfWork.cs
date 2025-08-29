using SenswiseCaseAPI.Infrastructure.Database.Context;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;

namespace SenswiseCaseAPI.Infrastructure.Database.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        public IUserRepository UserRepository { get; }
        public UserDbContext Context { get; }

        public UnitOfWork(UserDbContext context, IUserRepository userRepository)
        {
            UserRepository = userRepository;
            Context = context;
        }

        public void Dispose() => Context.Dispose();
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken) => await Context.SaveChangesAsync(cancellationToken);
    }
}
