
using UserRegSystem.Domain.Entities;

namespace UserRegSystem.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<bool> ExistsByEmailAsync(string email);
        IQueryable<User> GetAll();
        Task AddAsync(User user);
        Task SaveChangesAsync();
    }
}
