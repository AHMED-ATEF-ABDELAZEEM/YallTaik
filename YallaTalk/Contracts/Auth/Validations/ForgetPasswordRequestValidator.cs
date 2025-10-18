using FluentValidation;
using YallaTalk.Contracts.Auth.Requests;

namespace YallaTalk.Contracts.Auth.Validations
{
    public class ForgetPasswordRequestValidator : AbstractValidator<ForgetPasswordRequest>
    {
        public ForgetPasswordRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

        }
    }



}
