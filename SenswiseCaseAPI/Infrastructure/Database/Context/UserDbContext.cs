using Microsoft.EntityFrameworkCore;
using SenswiseCaseAPI.Domain.Entities;

namespace SenswiseCaseAPI.Infrastructure.Database.Context
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
