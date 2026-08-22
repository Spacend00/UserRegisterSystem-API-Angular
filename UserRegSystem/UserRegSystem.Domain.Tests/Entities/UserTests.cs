
using FluentAssertions;
using System.Diagnostics.Contracts;
using UserRegSystem.Domain.Entities;
using UserRegSystem.Domain.Enums;

namespace UserRegSystem.Domain.Tests.Entities
{
    public class UserTests
    {
        private User CreateValidUser()
        {
            return new User("Fatih", "Sultan", "istanbul@test.com", "hashed_password_123");
        }
        [Fact]
        public void UpdateProfile_ShouldUpdateAllData_WhenAllDataIsValid()
        {
            //Arrange
            var user = CreateValidUser();
            //Act
            user.UpdateProfile("Yıldırım", "Bayezit", "yıldırım@test.com");
            //Assert
            user.FirstName.Should().Be("Yıldırım");
            user.LastName.Should().Be("Bayezit");
            user.Email.Should().Be("yıldırım@test.com");
            user.UpdatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
        [Fact]
        public void UpdateProfile_ShouldUpdateFirstName_WhenFirstNameIsValid()
        {
            var user = CreateValidUser();

            user.UpdateProfile("Kartal", null, null);

            user.FirstName.Should().Be("Kartal");
            user.UpdatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("123Mehmet")]
        [InlineData("Konstantin_1453")]
        [InlineData("Bi zans")]
        public void UpdateProfile_ShouldThrowException_WhenFirstNameIsInvalid(string firstName)
        {
            //Arrange
            var user = CreateValidUser();
            //Act
            var act = () => user.UpdateProfile(firstName, null, null);
            //Assert
            act.Should().Throw<ArgumentException>();
            user.UpdatedDate.Should().BeNull();
        }
        [Fact]
        public void UpdateProfile_ShouldUpdateLastName_WhenLastNameIsValid()
        {
            var user = CreateValidUser();
            user.UpdateProfile(null, "Doğu", null);
            user.LastName.Should().Be("Doğu");
            user.UpdatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("123Mehmet")]
        [InlineData("Konstantin_1453")]
        [InlineData("Bi zans")]
        public void UpdateProfile_ShouldThrowException_WhenLastNameIsInvalid(string lastName)
        {
            var user = CreateValidUser();
            var act = () => user.UpdateProfile(null, lastName, null);
            act.Should().Throw<ArgumentException>();
            user.UpdatedDate.Should().BeNull();
        }
        [Fact]
        public void UpdateProfile_ShouldUpdateEmail_WhenEmailIsValid()
        {
            var user = CreateValidUser();
            user.UpdateProfile(null, null, "fatihsultan_123@test.com");
            user.Email.Should().Be("fatihsultan_123@test.com");
            user.UpdatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void UpdateProfile_ShouldThrowException_WhenEmailIsInvalid(string email)
        {
            var user = CreateValidUser();
            var act = () => user.UpdateProfile(null, null, email);
            act.Should().Throw<ArgumentException>();
            user.UpdatedDate.Should().BeNull();
        }
        [Fact]
        public void UpdateProfile_ShouldUpdatedDateIsNull_WhenAllDataIsNull()
        {
            var user = CreateValidUser();
            user.UpdateProfile(null, null, null);
            user.UpdatedDate.Should().BeNull();
        }
        [Fact]
        public void Activate_ShouldIsActiveTrue_WhenCall()
        {
            var user = CreateValidUser();
            user.Activate();
            user.IsActive.Should().BeTrue();
        }
        [Fact]
        public void Deactivate_ShouldIsActiveFalse_WhenCall()
        {
            var user = CreateValidUser();
            user.Deactivate();
            user.IsActive.Should().BeFalse();
        }
        [Fact]
        public void ChangePasswordHash_SholudUpdatePasswordHash_WhenPasswordHashIsValid()
        {
            var user = CreateValidUser();
            user.ChangePasswordHash("123_password_hashed");
            user.PasswordHash.Should().Be("123_password_hashed");
            user.UpdatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void ChangePasswordHash_SholudThrowException_WhenPasswordHashIsInvalid(string passwordHash)
        {
            var user = CreateValidUser();
            var act = () => user.ChangePasswordHash(passwordHash);
            act.Should().Throw<ArgumentException>();
            user.UpdatedDate.Should().BeNull();
        }
        [Fact]
        public void ChangeRole_ShouldUpdateRole_WhenRoleIsValid()
        {
            var user = CreateValidUser();
            user.ChangeRole(Role.Admin);
            user.Role.Should().Be(Role.Admin);
            user.UpdatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(99)]
        public void ChangeRole_ShouldThrowException_WhenRoleIsInvalid(int roleValue)
        {
            var user = CreateValidUser();
            var act = () => user.ChangeRole((Role) roleValue);
            act.Should().Throw<ArgumentException>();
            user.UpdatedDate.Should().BeNull();
        }
    }
}
