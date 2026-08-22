
using FluentAssertions;
using Moq;
using UserRegSystem.Application.Features.Auth.Register;
using UserRegSystem.Application.Interfaces;

namespace UserRegSystem.Application.Tests.Features.Auth.Register
{
    public class RegisterCommandHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly RegisterCommandHandler _handler;

        public RegisterCommandHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();

            _handler = new RegisterCommandHandler(_userRepositoryMock.Object, _passwordHasherMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenEmailAlreadyExist()
        {
            //Arrange
            var command = new RegisterCommand
            {
                FirstName = "Ahmet",
                LastName = "Yılmaz",
                Email = "Ahmet@test.com",
                Password = "Test1234"
            };

            _userRepositoryMock
                .Setup(repo => repo.ExistsByEmailAsync(command.Email))
                .ReturnsAsync(true);

            //Act
            var act = async () => await _handler.Handle(command, CancellationToken.None);

            //Assert
            await act.Should()
                .ThrowAsync<InvalidOperationException>()
                .WithMessage("Bu e-posta adresi zaten kayıtlı.");
                
        }
    }
}
