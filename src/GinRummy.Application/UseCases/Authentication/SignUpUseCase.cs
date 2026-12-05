using System;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Domain.Entities.Accounts.Emails;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Accounts.SignUp;
using GinRummy.Domain.Entities.Accounts.VerificationCodes;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.Authentication
{
    public class SignUpUseCase : ISignUpUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountRegistrar _accountRegistrar;
        private readonly VerificationCodeSender _codeSender;

        public SignUpUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountRegistrar accountRegistrar,
            VerificationCodeSender codeSender)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accountRegistrar = accountRegistrar ?? throw new ArgumentNullException(nameof(accountRegistrar));
            _codeSender = codeSender ?? throw new ArgumentNullException(nameof(codeSender));
        }

        public SignUpSummary SignUp(SignUpForm form, string localeCode)
        {
            SignUpSummary signUpSummary;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                SignUpResult signUpResult = _accountRegistrar.FindRejection(unitOfWork, form);
                if (signUpResult != SignUpResult.Created)
                {
                    signUpSummary = SignUpSummary.ForRejected(signUpResult);
                }
                else
                {
                    PlayerAccount account = _accountRegistrar.Register(unitOfWork, form, localeCode);
                    SendEmailResult sendEmailResult = _codeSender.Send(unitOfWork, account, VerificationPurpose.CreateAccount);
                    unitOfWork.Commit();
                    signUpSummary = SignUpSummary.ForCreated(account, sendEmailResult);
                }
            }

            return signUpSummary;
        }
    }
}
