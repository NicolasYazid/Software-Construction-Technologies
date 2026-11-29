using System;

namespace GinRummy.Domain.Entities.AccountProtection
{
    public class EmailDelivery
    {
        public EmailDelivery(DateTime sendAt, SendEmailResult sendEmailResult)
        {
            SendAt = sendAt;
            SendEmailResult = sendEmailResult;
        }

        public DateTime SendAt { get; private set; }

        public SendEmailResult SendEmailResult { get; private set; }
    }
}
