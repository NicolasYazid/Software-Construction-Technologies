using System;
using System.ServiceModel;

using GinRummy.Application.Ports.Authentication;
using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.Authentication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Services.Mappers.Authentication;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;

using CodeVerificationStatus = GinRummy.Contracts.DataContracts.Authentication.CodeVerificationStatus;
using DomainCodeRequestStatus = GinRummy.Domain.Entities.Authentication.CodeRequestStatus;
using DomainCodeVerificationStatus = GinRummy.Domain.Entities.Authentication.CodeVerificationStatus;
using DomainSignUpStatus = GinRummy.Domain.Entities.Authentication.SignUpStatus;

namespace GinRummy.Services.Services.Authentication
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class SignUpService : ISignUpService
    {
        private readonly ISignUpPort _signUpPort;
        private readonly IEmailVerificationPort _emailVerificationPort;
        private readonly ILogger<SignUpService> _logger;

        public SignUpService(
            ISignUpPort signUpPort,
            IEmailVerificationPort emailVerificationPort,
            ILogger<SignUpService> logger)
        {
            _signUpPort = signUpPort ?? throw new ArgumentNullException(nameof(signUpPort));
            _emailVerificationPort = emailVerificationPort ?? throw new ArgumentNullException(nameof(emailVerificationPort));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public SignUpOutcome SignUp(NewAccount newAccount)
        {
            SignUpForm form = SignUpFormMapper.MapToSignUpForm(newAccount);
            SignUpResult result = _signUpPort.SignUp(form, newAccount?.LocaleCode);
            LogSignUpResult(result);

            return SignUpOutcomeMapper.MapToSignUpOutcome(result);
        }

        public CodeVerificationStatus VerifyEmailByVerificationCode(string email, string verificationCode)
        {
            DomainCodeVerificationStatus status = _emailVerificationPort.VerifyEmail(email, verificationCode);
            if (status == DomainCodeVerificationStatus.Verified)
            {
                _logger.LogInformation("The email {Email} was verified.", email);
            }
            else
            {
                _logger.LogInformation("The verification of the email {Email} was refused as {Status}.", email, status);
            }

            return SignUpOutcomeMapper.MapToCodeVerificationStatus(status);
        }

        public CodeRequestOutcome ResendVerificationCode(string email)
        {
            CodeRequestResult result;
            try
            {
                result = _emailVerificationPort.ResendVerificationCode(email);
            }
            catch (VerificationEmailNotSentException ex)
            {
                _logger.LogError(ex, "The new code that verifies the email {Email} could not be emailed.", email);
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.CodeNotSent);
            }

            if (result.Status == DomainCodeRequestStatus.Sent)
            {
                _logger.LogInformation("A new code that verifies the email {Email} was requested.", email);
            }
            else
            {
                _logger.LogInformation("A new code for the email {Email} was refused as {Status}.", email, result.Status);
            }

            return SignUpOutcomeMapper.MapToCodeRequestOutcome(result);
        }

        private void LogSignUpResult(SignUpResult result)
        {
            if (result.Status != DomainSignUpStatus.Created)
            {
                _logger.LogInformation(
                    "A sign-up from {Caller} was refused as {Status}.",
                    CallerAddressCommon.DescribeCaller(),
                    result.Status);
            }
            else if (result.IsVerificationCodeSent)
            {
                _logger.LogInformation(
                    "Player {PlayerAccountId} created an account and was emailed its code.",
                    result.Account.PlayerAccountId);
            }
            else
            {
                _logger.LogError(
                    "Player {PlayerAccountId} created an account, but its code could not be emailed.",
                    result.Account.PlayerAccountId);
            }
        }
    }
}
