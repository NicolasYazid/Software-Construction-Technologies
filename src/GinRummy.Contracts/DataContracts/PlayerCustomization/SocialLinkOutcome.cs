using System.Runtime.Serialization;

namespace GinRummy.Contracts.DataContracts.PlayerCustomization
{
    [DataContract]
    public class SocialLinkOutcome
    {
        [DataMember]
        public ProfileEditStatus Status { get; set; }

        [DataMember]
        public SocialLinkDetails Link { get; set; }
    }
}
