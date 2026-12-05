using System;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Contracts.DataContracts.PlayerModeration;
using GinRummy.Contracts.Services.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Services.Mappers.PlayerModeration;

namespace GinRummy.Services.Notifiers
{
    public class PlayerModerationAnnouncer : IPlayerModerationAnnouncer
    {
        private readonly OnlinePlayers<IPlayerModerationCallback> _onlinePlayers;

        public PlayerModerationAnnouncer(OnlinePlayers<IPlayerModerationCallback> onlinePlayers)
        {
            _onlinePlayers = onlinePlayers ?? throw new ArgumentNullException(nameof(onlinePlayers));
        }

        public void AnnounceWarningReceived(Report report)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }

            PlayerModerationEvent playerModerationEvent = PlayerModerationMapper.MapToWarningReceivedEvent(report);
            SendPlayerModerationEvent(report.ReportedPlayerAccountId, playerModerationEvent);
        }

        public void AnnounceSanctionReceived(Sanction sanction)
        {
            if (sanction == null)
            {
                throw new ArgumentNullException(nameof(sanction));
            }

            PlayerModerationEvent playerModerationEvent = PlayerModerationMapper.MapToSanctionReceivedEvent(sanction);
            SendPlayerModerationEvent(sanction.PlayerAccountId, playerModerationEvent);
        }

        public void AnnounceAccountBanned(PermanentBan permanentBan)
        {
            if (permanentBan == null)
            {
                throw new ArgumentNullException(nameof(permanentBan));
            }

            PlayerModerationEvent playerModerationEvent = PlayerModerationMapper.MapToAccountBannedEvent(permanentBan);
            SendPlayerModerationEvent(permanentBan.PlayerAccountId, playerModerationEvent);
        }

        private void SendPlayerModerationEvent(int playerId, PlayerModerationEvent playerModerationEvent)
        {
            WcfCallbackDispatcher<IPlayerModerationCallback> playerDispatcher = _onlinePlayers.FindDispatcherOfPlayer(playerId);
            if (playerDispatcher != null)
            {
                playerDispatcher.EnqueueNotice(callback => callback.OnPlayerModerationEvent(playerModerationEvent));
            }
        }
    }
}
