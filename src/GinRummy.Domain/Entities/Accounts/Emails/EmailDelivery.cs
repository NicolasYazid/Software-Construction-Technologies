using System;

namespace GinRummy.Domain.Entities.Accounts.Emails
{
    public class EmailDelivery
    {
        public EmailDelivery(DateTime sendAt, SendEmailResult sendEmailResult)
        {
            ValidateDeliveryStatus(sendEmailResult);

            SendAt = sendAt;
            SendEmailResult = sendEmailResult;
        }

        public DateTime SendAt { get; private set; }
        public SendEmailResult SendEmailResult { get; private set; }

        private static void ValidateDeliveryStatus(SendEmailResult sendEmailResult)
        {
            if (!Enum.IsDefined(typeof(SendEmailResult), sendEmailResult))
            {
                throw new ArgumentOutOfRangeException(nameof(sendEmailResult), "The delivery status of the email is not valid.");
            }
        }
    }
}
