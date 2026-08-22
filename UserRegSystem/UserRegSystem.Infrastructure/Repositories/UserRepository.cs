
using Microsoft.EntityFrameworkCore;
using UserRegSystem.Application.Interfaces;
using UserRegSystem.Domain.Entities;
using UserRegSystem.Infrastructure.Persistence;

namespace UserRegSystem.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext appDbContext)
        {
            _dbContext = appDbContext;
        }
        public async Task AddAsync(User user)
        {
            await _dbContext.AddAsync(user);
        }

        public IQueryable<User> GetAll()
        {
            return _dbContext.Users.AsNoTracking();
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _dbContext.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
