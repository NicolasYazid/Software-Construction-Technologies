using System.Runtime.Serialization;

namespace GinRummy.Contracts.DataContracts.Authentication
{
    [DataContract]
    public class CodeRequestOutcome
    {
        [DataMember]
        public CodeRequestStatus Status { get; set; }

        [DataMember]
        public int RetryAfterSeconds { get; set; }
    }
}
