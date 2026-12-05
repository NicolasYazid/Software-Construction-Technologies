using GinRummy.Domain.Entities.Accounts.SignUp;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ISignUpUseCase
    {
        SignUpSummary SignUp(SignUpForm form, string localeCode);
    }
}
