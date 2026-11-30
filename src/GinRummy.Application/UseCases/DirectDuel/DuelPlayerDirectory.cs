using System;
using System.Collections.Generic;

using GinRummy.Domain;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.PlayerModeration;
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

        // A guest has no account to sanction, so only the bans of an account can keep a player out of the duels.
        public bool CanDuel(int playerId)
        {
            bool canDuel = true;
            if (!DuelPlayer.IsGuestId(playerId))
            {
                IList<Ban> bans;
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    bans = unitOfWork.ModerationRepository.GetBansOf(playerId);
                }

                canDuel = !_accessPolicy.IsSuspended(bans) ? true : false;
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
