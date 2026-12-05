using System;
using System.ServiceModel;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.EmailVerification;
using GinRummy.Domain.Entities.Accounts.SignUp;
using GinRummy.Services.Mappers.Authentication;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;
using CodeVerificationStatus = GinRummy.Contracts.DataContracts.Authentication.CodeVerificationStatus;

namespace GinRummy.Services.Services.Authentication
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class SignUpService : ISignUpService
    {
        private readonly ISignUpUseCase _signUpUseCase;
        private readonly IEmailVerificationUseCase _emailVerificationUseCase;
        private readonly ILogger<SignUpService> _logger;

        public SignUpService(
            ISignUpUseCase signUpUseCase,
            IEmailVerificationUseCase emailVerificationUseCase,
            ILogger<SignUpService> logger)
        {
            _signUpUseCase = signUpUseCase ?? throw new ArgumentNullException(nameof(signUpUseCase));
            _emailVerificationUseCase = emailVerificationUseCase ?? throw new ArgumentNullException(nameof(emailVerificationUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public SignUpOutcome SignUp(NewAccount newAccount)
        {
            SignUpForm form = SignUpFormMapper.MapToSignUpForm(newAccount);
            SignUpSummary signUpSummary = _signUpUseCase.SignUp(form, newAccount?.LocaleCode);
            LogSignUpResult(signUpSummary);

            return SignUpOutcomeMapper.MapToSignUpOutcome(signUpSummary);
        }

        public CodeVerificationStatus VerifyEmailByVerificationCode(string email, string verificationCode)
        {
            VerifyEmailResult verifyEmailResult = _emailVerificationUseCase.VerifyEmail(email, verificationCode);
            if (verifyEmailResult == VerifyEmailResult.Verified)
            {
                _logger.LogInformation("The email {Email} was verified.", email);
            }
            else
            {
                _logger.LogInformation(
                    "The verification of the email {Email} was refused as {VerifyEmailResult}.",
                    email,
                    verifyEmailResult);
            }

            return SignUpOutcomeMapper.MapToCodeVerificationStatus(verifyEmailResult);
        }

        public CodeRequestOutcome ResendVerificationCode(string email)
        {
            ResendVerificationCodeSummary resendVerificationCodeSummary;
            try
            {
                resendVerificationCodeSummary = _emailVerificationUseCase.ResendVerificationCode(email);
            }
            catch (VerificationEmailNotSentException ex)
            {
                _logger.LogError(ex, "The new code that verifies the email {Email} could not be emailed.", email);
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.CodeNotSent);
            }

            if (resendVerificationCodeSummary.ResendVerificationCodeResult == ResendVerificationCodeResult.Sent)
            {
                _logger.LogInformation("A new code that verifies the email {Email} was requested.", email);
            }
            else
            {
                _logger.LogInformation(
                    "A new code for the email {Email} was refused as {ResendVerificationCodeResult}.",
                    email,
                    resendVerificationCodeSummary.ResendVerificationCodeResult);
            }

            return SignUpOutcomeMapper.MapToCodeRequestOutcome(resendVerificationCodeSummary);
        }

        private void LogSignUpResult(SignUpSummary signUpSummary)
        {
            if (signUpSummary.SignUpResult != SignUpResult.Created)
            {
                _logger.LogInformation(
                    "A sign-up from {Caller} was refused as {SignUpResult}.",
                    CallerAddressCommon.DescribeCaller(),
                    signUpSummary.SignUpResult);
            }
            else if (signUpSummary.IsVerificationCodeSent)
            {
                _logger.LogInformation(
                    "Player {PlayerAccountId} created an account and was emailed its code.",
                    signUpSummary.Account.PlayerAccountId);
            }
            else
            {
                _logger.LogError(
                    "Player {PlayerAccountId} created an account, but its code could not be emailed.",
                    signUpSummary.Account.PlayerAccountId);
            }
        }
    }
}
