using System;
using System.ServiceModel;

using GinRummy.Client.Models;
using GinRummy.Client.SignUpServiceReference;
using Microsoft.Extensions.Logging;

namespace GinRummy.Client.ViewModels
{
    public class SignUpVerifyEmailViewModel : VerifyEmailViewModel
    {
        private const string RequiredFieldKey = "Error_ValRequiredField";
        private const string CodeNotSentKey = "Shared_CodeNotSent";
        private const string ServiceUnavailableKey = "Error_SysServiceUnavailable";

        private readonly Func<ISignUpService> _signUpServiceFactory;
        private readonly ILogger<SignUpVerifyEmailViewModel> _logger;

        // A client is created for every call because a client whose channel failed cannot be opened again.
        public SignUpVerifyEmailViewModel(
            string email,
            Func<ISignUpService> signUpServiceFactory,
            ILogger<SignUpVerifyEmailViewModel> logger)
            : base(VerificationPurpose.AccountSignUp, email)
        {
            _signUpServiceFactory = signUpServiceFactory ?? throw new ArgumentNullException(nameof(signUpServiceFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // The account exists even when its first email failed, so the screen opens telling it (CU-01 EX-06).
        public void ShowCodeNotSent()
        {
            IsCodeNotSentShown = true;
        }

        protected override void Verify()
        {
            ErrorMessageKey = null;
            if (string.IsNullOrEmpty(Code))
            {
                ErrorMessageKey = RequiredFieldKey;
                return;
            }

            CodeVerificationStatus? status = CallSignUpService(
                signUpService => (CodeVerificationStatus?)signUpService.VerifyEmailByVerificationCode(DestinationAddress, Code));
            if (status == CodeVerificationStatus.Verified)
            {
                base.Verify();
            }
            else if (status == CodeVerificationStatus.EmailAlreadyVerified)
            {
                ShowAlreadyVerified();
            }
            else if (status.HasValue)
            {
                _logger.LogInformation("The server refused the email verification as {Status}.", status.Value);
                ShowRejectedCode(status.Value);
            }
        }

        // A new code replaces the previous one on the server, so its time and its attempts start over (CU-09 FA-01).
        protected override void ResendCode()
        {
            ErrorMessageKey = null;
            IsCodeNotSentShown = false;
            CodeRequestOutcome outcome = CallSignUpService(signUpService => signUpService.ResendVerificationCode(DestinationAddress));
            if ((outcome != null) && (outcome.Status == CodeRequestStatus.Sent))
            {
                StartNewCode();
            }
            else if (outcome != null)
            {
                _logger.LogInformation("The server refused a new code as {Status}.", outcome.Status);
                ShowRefusedCodeRequest(outcome);
            }
        }

        private void StartNewCode()
        {
            base.ResendCode();
            RemainingAttempts = MaximumAttempts;
        }

        private void ShowRejectedCode(CodeVerificationStatus status)
        {
            switch (status)
            {
                case CodeVerificationStatus.CodeIncorrect:
                    RemainingAttempts = Math.Max(RemainingAttempts - AttemptJustUsed, 0);
                    break;
                case CodeVerificationStatus.CodeTooManyAttempts:
                    RemainingAttempts = 0;
                    break;
                default:
                    break;
            }

            ErrorMessageKey = SignUpResultCommon.ResolveMessageKey(status);
        }

        private void ShowRefusedCodeRequest(CodeRequestOutcome outcome)
        {
            if (outcome.Status == CodeRequestStatus.EmailAlreadyVerified)
            {
                ShowAlreadyVerified();
            }
            else
            {
                ErrorMessageKey = SignUpResultCommon.ResolveMessageKey(outcome.Status);
            }

            if (outcome.Status == CodeRequestStatus.ResendLimitReached)
            {
                RestartResendCountdown(TimeSpan.FromSeconds(outcome.RetryAfterSeconds));
            }
        }

        // An email that was already verified is not an error, so the screen shows its notice instead of a message (CU-09 FA-02).
        private void ShowAlreadyVerified()
        {
            StopCountdowns();
            IsAlreadyVerified = true;
        }

        // The mail server is the only failure the server declares; the new code exists anyway, so its time starts all the same.
        private void ShowServiceFault(ServiceFaultCode code)
        {
            if (code == ServiceFaultCode.CodeNotSent)
            {
                StartNewCode();
            }

            ErrorMessageKey = (code == ServiceFaultCode.CodeNotSent) ? CodeNotSentKey : ServiceUnavailableKey;
        }

        private TResult CallSignUpService<TResult>(Func<ISignUpService, TResult> operation)
        {
            TResult result = default(TResult);
            ISignUpService signUpService = _signUpServiceFactory();
            ICommunicationObject communicationObject = (ICommunicationObject)signUpService;
            try
            {
                result = operation(signUpService);
                communicationObject.Close();
            }
            catch (FaultException<ServiceFault> ex)
            {
                communicationObject.Abort();
                _logger.LogInformation(ex, "The server refused the email verification with the fault {FaultCode}.", ex.Detail.Code);
                ShowServiceFault(ex.Detail.Code);
            }
            catch (FaultException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The server could not complete the email verification.");
                OnErrorDialogRequested(ErrorDialogKind.ServiceUnavailable);
            }
            catch (EndpointNotFoundException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The sign-up service could not be reached.");
                OnErrorDialogRequested(ErrorDialogKind.ConnectionRefused);
            }
            catch (CommunicationException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The connection with the sign-up service was lost.");
                OnErrorDialogRequested(ErrorDialogKind.ConnectionLost);
            }
            catch (TimeoutException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The sign-up service timed out.");
                OnErrorDialogRequested(ErrorDialogKind.ConnectionLost);
            }

            return result;
        }
    }
}
