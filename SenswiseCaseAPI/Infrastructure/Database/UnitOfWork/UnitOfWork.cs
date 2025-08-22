using SenswiseCaseAPI.Infrastructure.Database.Context;

namespace SenswiseCaseAPI.Infrastructure.Database.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UserDbContext _context;

        public UnitOfWork(UserDbContext context)
        {
            _context = context;
        }

        public UserDbContext Context { get => _context; }
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
