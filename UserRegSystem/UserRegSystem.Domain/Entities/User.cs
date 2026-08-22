using System.Text.RegularExpressions;
using UserRegSystem.Domain.Enums;

namespace UserRegSystem.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public Role Role { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public DateTime? UpdatedDate { get; private set; }

        private User() { }

        public User(string firstName, string lastName, string email, string passwordHash, Role role = Role.User)
        {
            Id = Guid.NewGuid();
            SetFirstName(firstName);
            SetLastName(lastName);
            SetEmail(email);
            SetPasswordHash(passwordHash);
            SetRole(role);
            IsActive = true;
            CreatedDate = DateTime.UtcNow;
        }
        public void Activate()
        {
            if (IsActive != true)
            {
                IsActive = true;
                TouchUpdate();
            }            
        }
        public void Deactivate()
        {
            if (IsActive != false)
            {
                IsActive = false;
                TouchUpdate();
            }            
        }
        public void UpdateProfile(string? firstName, string? lastName, string? email)
        {
            bool isChanged = false;
            if(firstName is not null && firstName != FirstName)
            {
                SetFirstName(firstName);
                isChanged = true;
            }
            if(lastName is not null && lastName != LastName)
            {
                SetLastName(lastName);
                isChanged = true;
            }
            if(email is not null && email != Email)
            {
                SetEmail(email);
                isChanged = true;
            }
            if (isChanged) TouchUpdate();
        }
        public void ChangePasswordHash(string passwordHash)
        {
            SetPasswordHash(passwordHash);
            TouchUpdate();
        }
        public void ChangeRole(Role role)
        {
            SetRole(role);
            TouchUpdate();
        }
        private void SetFirstName(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentException("Ad boş olamaz.", nameof(firstName));
            if (!Regex.IsMatch(firstName, @"^[a-zA-ZçğıöşüÇĞİÖŞÜ]+$")) throw new ArgumentException("Ad sadece harflerden oluşmalıdır.", nameof(firstName));
            FirstName = firstName;
        }
        private void SetLastName(string lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentException("Soyad boş olamaz.", nameof(lastName));
            if (!Regex.IsMatch(lastName, @"^[a-zA-ZçğıöşüÇĞİÖŞÜ]+$")) throw new ArgumentException("Soyad sadece harflerden oluşmalıdır.", nameof(lastName));
            LastName = lastName;
        }
        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("E-posta boş olamaz.", nameof(email));
            Email = email.Trim().ToLowerInvariant();
        }
        private void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("Şifre boş olamaz.", nameof(passwordHash));
            PasswordHash = passwordHash;
        }
        private void SetRole(Role role)
        {
            if (!Enum.IsDefined(typeof(Role), role)) throw new ArgumentException("Geçerli bir rol giriniz.", nameof(role));
            Role = role;
        }
        private void TouchUpdate()
        {
            UpdatedDate = DateTime.UtcNow;
        }
    }
}
