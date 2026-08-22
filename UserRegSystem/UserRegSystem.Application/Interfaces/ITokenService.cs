
using UserRegSystem.Domain.Entities;

namespace UserRegSystem.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
