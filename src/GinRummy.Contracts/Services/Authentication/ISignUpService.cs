using System.ServiceModel;

using GinRummy.Contracts.DataContracts.Authentication;
using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Contracts.Services.Authentication
{
    [ServiceContract]
    public interface ISignUpService
    {
        [OperationContract]
        SignUpOutcome SignUp(NewAccount newAccount);

        [OperationContract]
        CodeVerificationStatus VerifyEmailByVerificationCode(string email, string verificationCode);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        CodeRequestOutcome ResendVerificationCode(string email);
    }
}
