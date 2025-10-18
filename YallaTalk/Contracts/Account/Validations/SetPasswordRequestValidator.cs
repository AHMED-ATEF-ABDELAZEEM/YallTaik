using FluentValidation;
using YallaTalk.Consts;
using YallaTalk.Contracts.Account.Requests;

namespace YallaTalk.Contracts.Account.Validations
{
    public class SetPasswordRequestValidator : AbstractValidator<SetPasswordRequest>
    {
        public SetPasswordRequestValidator()
        {
            RuleFor(x => x.Password)
                .NotEmpty()
                .Matches(PasswordRules.PasswordPattern)
                .WithMessage(PasswordRules.PasswordErrorMessage);

        }
    }
}
