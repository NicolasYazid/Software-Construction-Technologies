using System;

using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.DirectDuel
{
    public class DuelPlayerDirectory
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IClock _clock;

        public DuelPlayerDirectory(Func<IUnitOfWork> unitOfWorkFactory, AccountAccessPolicy accessPolicy, IClock clock)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public PendingChallenge CreateChallenge(int challengerId, int? challengedPublicTag, int? challengedGuestSessionId)
        {
            DuelPlayer challenger;
            DuelPlayer challenged;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                challenger = FindPlayer(unitOfWork, challengerId);
                challenged = FindPlayer(unitOfWork, challengedPublicTag, challengedGuestSessionId);
            }

            if (challenger == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a known player.");
            }

            PendingChallenge challenge = null;
            if (challenged != null)
            {
                challenge = new PendingChallenge(challenger, challenged, _clock.UtcNow);
            }

            return challenge;
        }

        public bool CanDuel(int playerId)
        {
            bool canDuel = true;
            if (!DuelPlayer.IsGuestId(playerId))
            {
                PermanentBan permanentBan;
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    permanentBan = unitOfWork.ModerationRepository.FindPermanentBanOf(playerId);
                }

                canDuel = !_accessPolicy.IsBanned(permanentBan) ? true : false;
            }

            return canDuel;
        }

        private static DuelPlayer FindPlayer(IUnitOfWork unitOfWork, int playerId)
        {
            DuelPlayer player;
            if (DuelPlayer.IsGuestId(playerId))
            {
                player = ToDuelPlayer(unitOfWork.GuestSessionRepository.FindById(-playerId));
            }
            else
            {
                player = ToDuelPlayer(unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerId));
            }

            return player;
        }

        private static DuelPlayer FindPlayer(IUnitOfWork unitOfWork, int? publicTag, int? guestSessionId)
        {
            DuelPlayer player = null;
            if (guestSessionId.HasValue)
            {
                player = ToDuelPlayer(unitOfWork.GuestSessionRepository.FindById(guestSessionId.Value));
            }
            else if (publicTag.HasValue)
            {
                player = ToDuelPlayer(unitOfWork.PlayerAccountRepository.FindByPublicTag(publicTag.Value));
            }

            return player;
        }

        private static DuelPlayer ToDuelPlayer(PlayerAccount playerAccount)
        {
            return (playerAccount != null)
                ? new DuelPlayer(playerAccount.PlayerAccountId, playerAccount.Username, playerAccount.PublicTag)
                : null;
        }

        private static DuelPlayer ToDuelPlayer(GuestSession guestSession)
        {
            return (guestSession != null) ? DuelPlayer.ForGuest(guestSession.GuestSessionId, guestSession.TemporalDisplayName) : null;
        }
    }
}
