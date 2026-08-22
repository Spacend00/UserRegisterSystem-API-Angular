
using MediatR;
using UserRegSystem.Application.Interfaces;

namespace UserRegSystem.Application.Features.Auth.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public LoginCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }
        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email)
                ?? throw new UnauthorizedAccessException("E-posta veya şifre hatalı.");

            var isValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
            if(!isValid) throw new UnauthorizedAccessException("E-posta veya şifre hatalı.");

            if (!user.IsActive) throw new UnauthorizedAccessException("Hesap aktif değil.");

            var token = _tokenService.GenerateToken(user);

            return new LoginResponse 
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

        }
    }
}
