using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ISignUpUseCase
    {
        SignUpSummary SignUp(SignUpForm form, string localeCode);
    }
}
