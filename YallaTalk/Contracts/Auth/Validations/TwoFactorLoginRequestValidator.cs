using FluentValidation;
using YallaTalk.Contracts.Account.Requests;

namespace YallaTalk.Contracts.Auth.Validations
{
    public class TwoFactorLoginRequestValidator : AbstractValidator<TwoFactorLoginRequest>
    {
        public TwoFactorLoginRequestValidator()
        {
            RuleFor(x => x.SessionId)
                .NotEmpty()
                .NotNull();


            RuleFor(x => x.Code)
                .NotEmpty()
                .NotNull()
                .Length(6);
        }
    }



}
