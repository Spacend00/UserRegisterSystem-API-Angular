
using MediatR;
using UserRegSystem.Application.Interfaces;

namespace UserRegSystem.Application.Features.Auth.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegisterResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var exists = await _userRepository.ExistsByEmailAsync(request.Email);
            if (exists) throw new InvalidOperationException("Bu e-posta adresi zaten kayıtlı.");

            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var user = new Domain.Entities.User(
                request.FirstName,
                request.LastName,
                request.Email,
                passwordHash);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return new RegisterResponse { Id = user.Id, Email = user.Email };
        }
    }
}
