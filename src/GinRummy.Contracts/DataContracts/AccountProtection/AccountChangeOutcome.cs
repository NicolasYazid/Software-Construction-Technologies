using System.Runtime.Serialization;

namespace GinRummy.Contracts.DataContracts.AccountProtection
{
    [DataContract]
    public class AccountChangeOutcome
    {
        [DataMember]
        public AccountChangeStatus Status { get; set; }

        [DataMember]
        public int RetryAfterSeconds { get; set; }
    }
}
