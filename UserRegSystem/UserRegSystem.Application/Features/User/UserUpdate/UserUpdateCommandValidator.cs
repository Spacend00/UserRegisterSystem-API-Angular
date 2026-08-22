
using FluentValidation;

namespace UserRegSystem.Application.Features.User.UserUpdate
{
    public class UserUpdateCommandValidator : AbstractValidator<UserUpdateCommand>
    {
        public UserUpdateCommandValidator() 
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id kısmı boş olamaz.");

            RuleFor(x => x.FirstName)
                .MaximumLength(50).WithMessage("Ad 50 karakteri geçmemelidir.")
                .Matches(@"^[a-zA-ZçğıöşüÇĞİÖŞÜ]+$").WithMessage("Ad sadece harflerden oluşmalıdır.");

            RuleFor(x => x.LastName)
                .MaximumLength(50).WithMessage("Soyad kısmı 50 karakteri geçmemelidir.")
                .Matches(@"^[a-zA-ZçğıöşüÇĞİÖŞÜ]+$").WithMessage("Soyad sadece harflerden oluşmalıdır.");

            RuleFor(x => x.Email).EmailAddress().WithMessage("Geçerli bir e-posta giriniz.");
        }
    }
}
