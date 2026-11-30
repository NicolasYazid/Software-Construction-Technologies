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
        public string BanReasonKey { get; set; }

        [DataMember]
        public string BanMessageKey { get; set; }
    }
}
