using FluentValidation;
using YallaTalk.Contracts.Account.Requests;

namespace YallaTalk.Contracts.Account.Validations
{
    public class DisableTwoFactorRequestValidator : AbstractValidator<DisableTwoFactorRequest>
    {
        public DisableTwoFactorRequestValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .NotNull()
                .Length(6);

        }
    }



}
