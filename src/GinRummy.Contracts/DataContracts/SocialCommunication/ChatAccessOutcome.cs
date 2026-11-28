using System;
using System.Runtime.Serialization;

namespace GinRummy.Contracts.DataContracts.SocialCommunication
{
    [DataContract]
    public class ChatAccessOutcome
    {
        [DataMember]
        public ChatAccessStatus Status { get; set; }

        [DataMember]
        public string RestrictionReasonName { get; set; }

        [DataMember]
        public DateTime? RestrictionExpiresAt { get; set; }
    }
}
