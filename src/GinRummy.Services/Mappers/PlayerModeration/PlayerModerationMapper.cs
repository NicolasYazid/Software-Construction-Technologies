using System;

using GinRummy.Contracts.DataContracts.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration;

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
