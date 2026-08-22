
using MediatR;
using UserRegSystem.Application.Interfaces;

namespace UserRegSystem.Application.Features.User.UserUpdate
{
    public class UserUpdateCommandHandler : IRequestHandler<UserUpdateCommand>
    {
        private readonly IUserRepository _userRepository;
        public UserUpdateCommandHandler(IUserRepository userRepository) => _userRepository = userRepository;
        public async Task Handle(UserUpdateCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null) throw new Exception("Bu id'ye ait kullanıcı bulunamadı.");
            if (!user.IsActive) throw new InvalidOperationException("Bu kullanucı silinmiş. Lütfen bir yetkili ile iletişime geçiniz.");

            user.UpdateProfile(request.FirstName, request.LastName, request.Email);

            await _userRepository.SaveChangesAsync();
        }
    }
}
