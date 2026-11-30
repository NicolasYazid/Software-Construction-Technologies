using System;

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

        public static ChatAccess ForAllowed()
        {
            return new ChatAccess();
        }

        public static ChatAccess ForRestricted(string reasonKey, string messageKey, DateTime endsAt)
        {
            return new ChatAccess
            {
                IsRestricted = true,
                RestrictionReasonKey = reasonKey,
                RestrictionMessageKey = messageKey,
                RestrictionEndsAt = endsAt
            };
        }
    }
}
