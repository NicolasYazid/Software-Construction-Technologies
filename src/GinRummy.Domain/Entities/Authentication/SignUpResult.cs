using System;

using GinRummy.Domain.Entities.AccountProtection;

namespace GinRummy.Domain.Entities.Authentication
{
    public class SignUpResult
    {
        private SignUpResult(SignUpStatus status, PlayerAccount account, EmailDeliveryStatus deliveryStatus)
        {
            Status = status;
            Account = account;
            DeliveryStatus = deliveryStatus;
        }

        public SignUpStatus Status { get; private set; }

        public PlayerAccount Account { get; private set; }

        public EmailDeliveryStatus DeliveryStatus { get; private set; }

        public bool IsVerificationCodeSent
        {
            get { return DeliveryStatus == EmailDeliveryStatus.Sent ? true : false; }
        }

        public static SignUpResult ForCreated(PlayerAccount account, EmailDeliveryStatus deliveryStatus)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account));
            }

            return new SignUpResult(SignUpStatus.Created, account, deliveryStatus);
        }

        public static SignUpResult ForRejected(SignUpStatus status)
        {
            return new SignUpResult(status, null, EmailDeliveryStatus.Failed);
        }
    }
}
