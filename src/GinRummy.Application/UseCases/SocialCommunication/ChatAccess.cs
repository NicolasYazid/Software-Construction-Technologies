using System;

using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;

namespace GinRummy.Application.UseCases.SocialCommunication
{
    public sealed class ChatAccess
    {
        private ChatAccess()
        {
        }

        public bool IsRestricted { get; private set; }
        public string RestrictionReasonKey { get; private set; }
        public string RestrictionMessageKey { get; private set; }
        public DateTime? RestrictionEndsAt { get; private set; }
        public bool IsFriendChatBlocked { get; private set; }

        public static ChatAccess ForAllowed()
        {
            return new ChatAccess();
        }

        public static ChatAccess ForRestricted(Sanction sanction)
        {
            if (sanction == null)
            {
                throw new ArgumentNullException(nameof(sanction));
            }

            return new ChatAccess
            {
                IsRestricted = true,
                RestrictionReasonKey = sanction.ReasonKey,
                RestrictionMessageKey = sanction.MessageKey,
                RestrictionEndsAt = sanction.EndsAt,
                IsFriendChatBlocked = SanctionRules.IsChannelBlocked(sanction, MessageChannel.Friend)
            };
        }
    }
}
