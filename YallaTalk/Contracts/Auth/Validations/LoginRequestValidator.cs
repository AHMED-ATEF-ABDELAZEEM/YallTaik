using FluentValidation;
using YallaTalk.Consts;
using YallaTalk.Contracts.Auth.Requests;

namespace YallaTalk.Contracts.Auth.Validations
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.password)
                .NotEmpty()
                .Matches(PasswordRules.PasswordPattern)
                .WithMessage(PasswordRules.PasswordErrorMessage);

        }
    }
}
