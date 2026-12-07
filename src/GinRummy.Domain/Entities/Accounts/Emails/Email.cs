using System;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;

namespace GinRummy.Domain.Entities.Accounts.Emails
{
    public class Email
    {
        public const int DestinationAddressMaxLength = PlayerAccount.EmailMaxLength;

        public const int DeliveryStatusNameMaxLength = 20;

        public Email(int verificationCodeId, string destinationAddress, EmailDelivery delivery)
        {
            if (delivery == null)
            {
                throw new ArgumentNullException(nameof(delivery));
            }

            ValidateVerificationCodeId(verificationCodeId);
            ValidateDestinationAddress(destinationAddress);
            ValidateDeliveryStatus(delivery.SendEmailResult);

            VerificationCodeId = verificationCodeId;
            DestinationAddress = destinationAddress.Trim();
            SendAt = delivery.SendAt;
            DeliveryStatusName = delivery.SendEmailResult.ToString();
        }

        private Email()
        {
        }

        public int EmailId { get; private set; }
        public int VerificationCodeId { get; private set; }
        public string DestinationAddress { get; private set; }
        public DateTime SendAt { get; private set; }
        public string DeliveryStatusName { get; private set; }

        public SendEmailResult SendEmailResult
        {
            get { return (SendEmailResult)Enum.Parse(typeof(SendEmailResult), DeliveryStatusName); }
        }

        private static void ValidateVerificationCodeId(int verificationCodeId)
        {
            if (verificationCodeId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(verificationCodeId),
                    "The ID of the verification code linked to the email must be positive.");
            }
        }

        private static void ValidateDestinationAddress(string destinationAddress)
        {
            if (string.IsNullOrWhiteSpace(destinationAddress))
            {
                throw new ArgumentException("The destination address of the verification email is required.", nameof(destinationAddress));
            }

            if (destinationAddress.Trim().Length > DestinationAddressMaxLength)
            {
                throw new ArgumentException("The destination address of the verification email is too long.", nameof(destinationAddress));
            }
        }

        private static void ValidateDeliveryStatus(SendEmailResult sendEmailResult)
        {
            if (!Enum.IsDefined(typeof(SendEmailResult), sendEmailResult))
            {
                throw new ArgumentOutOfRangeException(nameof(sendEmailResult), "Delivery status is not valid.");
            }
        }
    }
}
