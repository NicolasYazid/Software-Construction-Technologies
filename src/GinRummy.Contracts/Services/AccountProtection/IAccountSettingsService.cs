using System.ServiceModel;

using GinRummy.Contracts.DataContracts.AccountProtection;
using GinRummy.Contracts.Faults.Shared;

namespace GinRummy.Contracts.Services.AccountProtection
{
    [ServiceContract]
    public interface IAccountSettingsService
    {
        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountSettingsDetails GetAccountSettings(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome RequestTwoFactorActivation(string accessToken);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome ConfirmTwoFactorActivation(string accessToken, string verificationCode);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome DisableTwoFactor(string accessToken, string password);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome RequestPasswordChange(string accessToken, string currentPassword, string newPassword);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome ConfirmPasswordChange(string accessToken, string newPassword, string verificationCode);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome RequestEmailChange(string accessToken, string newEmail);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        AccountChangeOutcome ConfirmEmailChange(string accessToken, string newEmail, string verificationCode);

        [OperationContract]
        [FaultContract(typeof(ServiceFault))]
        void ChangeChatFilter(string accessToken, bool isChatFilterEnabled);
    }
}
