
using MediatR;

namespace UserRegSystem.Application.Features.User.Queries.GetUserById
{
    public class GetUserByIdQuery : IRequest<UserResponse>
    {
        public Guid Id { get; set; }
        public GetUserByIdQuery(Guid id) => Id = id;
    }
}
