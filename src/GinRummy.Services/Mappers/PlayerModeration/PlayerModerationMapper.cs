using System;

using GinRummy.Contracts.DataContracts.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;

namespace GinRummy.Services.Mappers.PlayerModeration
{
    public static class PlayerModerationMapper
    {
        public static PlayerModerationEvent MapToWarningReceivedEvent(Report report)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }

            return new PlayerModerationEvent
            {
                PlayerModerationEventKind = PlayerModerationEventKind.WarningReceived,
                ReportedContent = report.ReportedContent,
                MessageSentAt = report.MessageSentAt
            };
        }

        public static PlayerModerationEvent MapToSanctionReceivedEvent(Sanction sanction)
        {
            if (sanction == null)
            {
                throw new ArgumentNullException(nameof(sanction));
            }

            return new PlayerModerationEvent
            {
                PlayerModerationEventKind = PlayerModerationEventKind.SanctionReceived,
                SanctionReasonKey = sanction.ReasonKey,
                SanctionMessageKey = sanction.MessageKey,
                SanctionStartsAt = sanction.StartsAt,
                SanctionEndsAt = sanction.EndsAt,
                IsFriendChatBlocked = SanctionRules.IsChannelBlocked(sanction, MessageChannel.Friend)
            };
        }

        public static PlayerModerationEvent MapToAccountBannedEvent(PermanentBan permanentBan)
        {
            if (permanentBan == null)
            {
                throw new ArgumentNullException(nameof(permanentBan));
            }

            return new PlayerModerationEvent
            {
                PlayerModerationEventKind = PlayerModerationEventKind.AccountBanned,
                BanReasonKey = permanentBan.ReasonKey,
                BanMessageKey = permanentBan.MessageKey
            };
        }
    }
}
