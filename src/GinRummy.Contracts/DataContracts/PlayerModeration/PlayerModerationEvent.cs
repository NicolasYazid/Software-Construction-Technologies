using System;
using System.Runtime.Serialization;

namespace GinRummy.Contracts.DataContracts.PlayerModeration
{
    [DataContract]
    public class PlayerModerationEvent
    {
        [DataMember]
        public PlayerModerationEventKind PlayerModerationEventKind { get; set; }

        [DataMember]
        public string ReportedContent { get; set; }

        [DataMember]
        public DateTime MessageSentAt { get; set; }

        [DataMember]
        public string SanctionReasonKey { get; set; }

        [DataMember]
        public string SanctionMessageKey { get; set; }

        [DataMember]
        public DateTime SanctionStartsAt { get; set; }

        [DataMember]
        public DateTime SanctionEndsAt { get; set; }

        [DataMember]
        public bool IsFriendChatBlocked { get; set; }

        [DataMember]
        public string BanReasonKey { get; set; }

        [DataMember]
        public string BanMessageKey { get; set; }
    }
}
