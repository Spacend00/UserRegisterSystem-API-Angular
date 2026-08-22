
using MediatR;

namespace UserRegSystem.Application.Features.User.Queries.GetAllActiveUsers
{
    public class GetAllActiveUsersQuery : IRequest<List<UserResponse>>
    {
    }
}
