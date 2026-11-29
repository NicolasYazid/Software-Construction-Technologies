using GinRummy.Domain.Entities.Authentication;

namespace GinRummy.Application.Ports.Authentication
{
    public interface ISignUpPort
    {
        SignUpSummary SignUp(SignUpForm form, string localeCode);
    }
}
