using FluentValidation;
using YallaTalk.Contracts.Auth.Requests;

namespace YallaTalk.Contracts.Auth.Validations
{
    public class ResendConfirmationEmailRequestValidator : AbstractValidator<ResendConfirmationEmailRequest>
    {
        public ResendConfirmationEmailRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

        }
    }
}
