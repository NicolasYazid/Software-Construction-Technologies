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
        public string RestrictionReasonKey { get; set; }

        [DataMember]
        public string RestrictionMessageKey { get; set; }

        [DataMember]
        public DateTime? RestrictionEndsAt { get; set; }

        [DataMember]
        public bool IsFriendChatBlocked { get; set; }
    }
}
