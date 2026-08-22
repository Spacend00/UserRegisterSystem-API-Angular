
using MediatR;

namespace UserRegSystem.Application.Features.User.UserUpdate
{
    public class UserUpdateCommand : IRequest
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
    }
}
