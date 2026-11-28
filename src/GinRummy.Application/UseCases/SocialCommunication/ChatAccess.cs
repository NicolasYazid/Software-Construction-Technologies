using System;

namespace GinRummy.Application.UseCases.SocialCommunication
{
    public sealed class ChatAccess
    {
        private ChatAccess(bool isRestricted, string restrictionReasonName, DateTime? restrictionExpiresAt)
        {
            IsRestricted = isRestricted;
            RestrictionReasonName = restrictionReasonName;
            RestrictionExpiresAt = restrictionExpiresAt;
        }

        public bool IsRestricted { get; private set; }

        public string RestrictionReasonName { get; private set; }

        public DateTime? RestrictionExpiresAt { get; private set; }

        public static ChatAccess ForAllowed()
        {
            return new ChatAccess(false, null, null);
        }

        public static ChatAccess ForRestricted(string reasonName, DateTime? expiresAt)
        {
            return new ChatAccess(true, reasonName, expiresAt);
        }
    }
}
