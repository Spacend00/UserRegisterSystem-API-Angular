
using MediatR;

namespace UserRegSystem.Application.Features.User.Queries.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<List<UserResponse>>
    {
    }
}
