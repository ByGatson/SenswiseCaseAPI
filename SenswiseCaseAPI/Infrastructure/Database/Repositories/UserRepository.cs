using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SenswiseCaseAPI.Domain.Entities;
using SenswiseCaseAPI.Exceptions;
using SenswiseCaseAPI.Infrastructure.Database.Context;

namespace SenswiseCaseAPI.Infrastructure.Database.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserDbContext _context;

        public UserRepository(UserDbContext context)
        {
            _context = context;
        }

        public async Task<EntityEntry<User>> AddAsync(User entity) => await _context.Users.AddAsync(entity);

        public async Task<List<User>> GetAllAsync() => await _context.Users.ToListAsync();

        public async Task<EntityEntry<User>> RemoveAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null) throw new UserNotFoundException();
            var response = _context.Users.Remove(user);
            return response;
        }
        public EntityEntry<User> Update(User entity) => _context.Users.Update(entity);
    }
}
