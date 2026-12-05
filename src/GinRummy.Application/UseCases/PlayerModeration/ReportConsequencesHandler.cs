using System;

using GinRummy.Application.Ports.Gameplay;
using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;

namespace GinRummy.Application.UseCases.PlayerModeration
{
    public class ReportConsequencesHandler
    {
        private readonly IPlayerModerationAnnouncer _playerModerationAnnouncer;
        private readonly BannedPlayerAccounts _bannedPlayerAccounts;
        private readonly IPlayRoundUseCase _playRoundUseCase;

        public ReportConsequencesHandler(
            IPlayerModerationAnnouncer playerModerationAnnouncer,
            BannedPlayerAccounts bannedPlayerAccounts,
            IPlayRoundUseCase playRoundUseCase)
        {
            _playerModerationAnnouncer = playerModerationAnnouncer ?? throw new ArgumentNullException(nameof(playerModerationAnnouncer));
            _bannedPlayerAccounts = bannedPlayerAccounts ?? throw new ArgumentNullException(nameof(bannedPlayerAccounts));
            _playRoundUseCase = playRoundUseCase ?? throw new ArgumentNullException(nameof(playRoundUseCase));
        }

        public void HandleWarningRecorded(object sender, Report report)
        {
            if (report == null)
            {
                throw new ArgumentNullException(nameof(report));
            }

            _playerModerationAnnouncer.AnnounceWarningReceived(report);
        }

        public void HandleSanctionRecorded(object sender, Sanction sanction)
        {
            if (sanction == null)
            {
                throw new ArgumentNullException(nameof(sanction));
            }

            _playerModerationAnnouncer.AnnounceSanctionReceived(sanction);
        }

        public void HandlePermanentBanRecorded(object sender, PermanentBan permanentBan)
        {
            if (permanentBan == null)
            {
                throw new ArgumentNullException(nameof(permanentBan));
            }

            _bannedPlayerAccounts.AddPlayer(permanentBan.PlayerAccountId);
            _playRoundUseCase.ForfeitRound(permanentBan.PlayerAccountId);
            _playerModerationAnnouncer.AnnounceAccountBanned(permanentBan);
        }
    }
}
