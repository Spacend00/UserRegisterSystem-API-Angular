
using MediatR;

namespace UserRegSystem.Application.Features.User.UserSoftDelete
{
    public class UserSoftDeleteCommand : IRequest
    {
        public Guid Id { get; set; }
        public UserSoftDeleteCommand(Guid id)
        {
            Id = id;
        }
    }
}
