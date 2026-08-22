
using MediatR;
using UserRegSystem.Application.Interfaces;

namespace UserRegSystem.Application.Features.User.UserSoftDelete
{
    public class UserSoftDeleteCommandHandler : IRequestHandler<UserSoftDeleteCommand>
    {
        private readonly IUserRepository _userRepository;
        public UserSoftDeleteCommandHandler(IUserRepository userRepository) => _userRepository = userRepository;
        public async Task Handle(UserSoftDeleteCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null) throw new Exception("Kullanıcı bulunamadı veya id yanlış");

            if (!user.IsActive) throw new InvalidOperationException("Bu kullanıcı zaten silinmiş.");
            user.Deactivate();

            await _userRepository.SaveChangesAsync();
        }
    }
}
