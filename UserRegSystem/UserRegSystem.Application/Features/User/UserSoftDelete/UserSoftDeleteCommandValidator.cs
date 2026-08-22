
using FluentValidation;

namespace UserRegSystem.Application.Features.User.UserSoftDelete
{
    public class UserSoftDeleteCommandValidator : AbstractValidator<UserSoftDeleteCommand>
    {
        public UserSoftDeleteCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id kısmı boş olamaz.");
        }
    }
}
