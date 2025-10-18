using FluentValidation;
using YallaTalk.Contracts.Account.Requests;

namespace YallaTalk.Contracts.Account.Validations
{
    public class EnableTwoFactorRequestValidator : AbstractValidator<EnableTwoFactorRequest>
    {
        public EnableTwoFactorRequestValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .NotNull()
                .Length(6);
        }
    }
}
