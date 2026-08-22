
using MediatR;
using Microsoft.EntityFrameworkCore;
using UserRegSystem.Application.Interfaces;

namespace UserRegSystem.Application.Features.User.Queries.GetAllActiveUsers
{
    public class GetAllActiveUsersQueryHandler : IRequestHandler<GetAllActiveUsersQuery, List<UserResponse>>
    {
        private readonly IUserRepository _userRepository;
        public GetAllActiveUsersQueryHandler(IUserRepository userRepository) => _userRepository = userRepository;
        public async Task<List<UserResponse>> Handle(GetAllActiveUsersQuery request, CancellationToken cancellationToken)
        {
            var query = _userRepository.GetAll().Where(x => x.IsActive);
            var users = await query.Select(x => new UserResponse
            {
                Id = x.Id,
                FullName = $"{x.FirstName} {x.LastName}",
                Email = x.Email,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate,
                UpdatedDate = x.UpdatedDate
            }).ToListAsync();
            return users;
        }
    }
}
