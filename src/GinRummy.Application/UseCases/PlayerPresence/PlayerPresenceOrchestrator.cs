using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.Ports.PlayerPresence;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.Accounts.Guests;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Friendships;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Entities.PlayerPresence;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.PlayerPresence
{
    public class PlayerPresenceOrchestrator : IPlayerPresenceOrchestrator
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IPlayerPresenceAnnouncer _announcer;
        private readonly RankResolver _rankResolver;

        public PlayerPresenceOrchestrator(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            IPlayerPresenceAnnouncer announcer)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _announcer = announcer ?? throw new ArgumentNullException(nameof(announcer));
            _rankResolver = new RankResolver();
        }

        public AccessTokenOwner IdentifyByAccessToken(string accessToken)
        {
            AccessTokenOwner owner = _accessPolicy.IdentifyByAccessToken(accessToken);
            RankedPlayer identifiedPlayer;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                identifiedPlayer = FindRankedPlayer(unitOfWork, owner);
            }

            if (identifiedPlayer == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a player or a guest.");
            }

            return owner;
        }

        public void AnnouncePlayerState(
            AccessTokenOwner playerWithNewState,
            PlayerPresenceState playerPresenceState,
            IList<OnlinePlayer> onlinePlayers)
        {
            RankedPlayer rankedPlayerWithNewState;
            IList<int> friendPlayerAccountIds;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                rankedPlayerWithNewState = FindRankedPlayer(unitOfWork, playerWithNewState);
                friendPlayerAccountIds = GetFriendPlayerAccountIds(unitOfWork, playerWithNewState);
            }

            if (rankedPlayerWithNewState == null)
            {
                return;
            }

            foreach (OnlinePlayer onlinePlayer in onlinePlayers)
            {
                if (!onlinePlayer.AccessTokenOwner.Equals(playerWithNewState))
                {
                    bool isFriend = onlinePlayer.AccessTokenOwner.PlayerAccountId.HasValue
                        && friendPlayerAccountIds.Contains(onlinePlayer.AccessTokenOwner.PlayerAccountId.Value)
                        ? true
                        : false;
                    PlayerPresenceChange change = new PlayerPresenceChange(rankedPlayerWithNewState, playerPresenceState, isFriend);
                    _announcer.SendPlayerPresenceChange(onlinePlayer.AccessTokenOwner, change);
                }
            }
        }

        public void ReportCurrentPresenceStateOfPlayers(AccessTokenOwner subscriber, IList<OnlinePlayer> onlinePlayers)
        {
            IList<PlayerAccount> registeredPlayerAccounts;
            IList<PlayerStatistics> allPlayerStatistics;
            IList<Rank> ranks;
            IList<RankedPlayer> onlineGuests;
            IList<int> friendPlayerAccountIds;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                registeredPlayerAccounts = unitOfWork.PlayerAccountRepository.GetAllPlayers();
                allPlayerStatistics = unitOfWork.RankingRepository.GetStatisticsRankedByScore();
                ranks = unitOfWork.RankingRepository.GetAllRanks();
                onlineGuests = FindOtherOnlineGuests(unitOfWork, onlinePlayers, subscriber);
                friendPlayerAccountIds = GetFriendPlayerAccountIds(unitOfWork, subscriber);
            }

            IList<PlayerAccount> otherPlayerAccounts = GetPlayersExcept(registeredPlayerAccounts, subscriber);
            IList<RankedPlayer> rankedPlayers = RankPlayers(otherPlayerAccounts, allPlayerStatistics, ranks).Concat(onlineGuests).ToList();
            IList<AccessTokenOwner> onlineOwners = GetOnlineOwners(onlinePlayers);
            PlayersByState lists = new PlayersByState(rankedPlayers, onlineOwners, friendPlayerAccountIds);

            _announcer.SendCurrentPresenceStateOfPlayers(subscriber, lists);
        }

        private RankedPlayer FindRankedPlayer(IUnitOfWork unitOfWork, AccessTokenOwner owner)
        {
            RankedPlayer rankedPlayer = null;
            if (owner.IsGuest)
            {
                rankedPlayer = FindGuest(unitOfWork, owner.GuestSessionId.Value);
            }
            else
            {
                int playerAccountId = owner.PlayerAccountId.Value;
                PlayerAccount playerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(playerAccountId);
                if (playerAccount != null)
                {
                    rankedPlayer = RankPlayer(
                        playerAccount,
                        unitOfWork.PlayerAccountRepository.FindStatistics(playerAccountId),
                        unitOfWork.RankingRepository.GetAllRanks());
                }
            }

            return rankedPlayer;
        }

        private static IList<RankedPlayer> FindOtherOnlineGuests(
            IUnitOfWork unitOfWork,
            IList<OnlinePlayer> onlinePlayers,
            AccessTokenOwner subscriber)
        {
            IList<RankedPlayer> onlineGuests = new List<RankedPlayer>();
            foreach (OnlinePlayer onlinePlayer in onlinePlayers)
            {
                AccessTokenOwner owner = onlinePlayer.AccessTokenOwner;
                bool isOtherGuest = owner.IsGuest && !owner.Equals(subscriber) ? true : false;
                RankedPlayer guest = isOtherGuest ? FindGuest(unitOfWork, owner.GuestSessionId.Value) : null;
                if (guest != null)
                {
                    onlineGuests.Add(guest);
                }
            }

            return onlineGuests;
        }

        private static RankedPlayer FindGuest(IUnitOfWork unitOfWork, int guestSessionId)
        {
            GuestSession guest = unitOfWork.GuestSessionRepository.FindById(guestSessionId);
            RankedPlayer rankedGuest = null;
            if (guest != null)
            {
                rankedGuest = new RankedPlayer(guest);
            }

            return rankedGuest;
        }

        private IList<RankedPlayer> RankPlayers(
            IList<PlayerAccount> playerAccounts,
            IList<PlayerStatistics> allPlayerStatistics,
            IList<Rank> ranks)
        {
            Dictionary<int, PlayerStatistics> playerStatisticsByPlayerAccountId =
                allPlayerStatistics.ToDictionary(playerStatistics => playerStatistics.PlayerAccountId);
            IList<RankedPlayer> rankedPlayers = new List<RankedPlayer>();
            foreach (PlayerAccount playerAccount in playerAccounts)
            {
                PlayerStatistics playerStatistics;
                playerStatisticsByPlayerAccountId.TryGetValue(playerAccount.PlayerAccountId, out playerStatistics);
                rankedPlayers.Add(RankPlayer(playerAccount, playerStatistics, ranks));
            }

            return rankedPlayers;
        }

        private RankedPlayer RankPlayer(PlayerAccount playerAccount, PlayerStatistics playerStatistics, IList<Rank> ranks)
        {
            int score = 0;
            if (playerStatistics != null)
            {
                score = playerStatistics.Score;
            }

            return new RankedPlayer(playerAccount, score, _rankResolver.ResolveRank(score, ranks));
        }

        private static IList<int> GetFriendPlayerAccountIds(IUnitOfWork unitOfWork, AccessTokenOwner owner)
        {
            IList<int> friendPlayerAccountIds = new List<int>();
            if (!owner.IsGuest)
            {
                int playerAccountId = owner.PlayerAccountId.Value;
                IList<Friendship> friendships = unitOfWork.FriendshipRepository.GetFriendshipsOf(playerAccountId);
                foreach (Friendship friendship in friendships)
                {
                    friendPlayerAccountIds.Add(friendship.GetFriendIdOf(playerAccountId));
                }
            }

            return friendPlayerAccountIds;
        }

        private static IList<PlayerAccount> GetPlayersExcept(IList<PlayerAccount> playerAccounts, AccessTokenOwner excludedOwner)
        {
            IList<PlayerAccount> otherPlayerAccounts = new List<PlayerAccount>();
            foreach (PlayerAccount playerAccount in playerAccounts)
            {
                if (excludedOwner.PlayerAccountId != playerAccount.PlayerAccountId)
                {
                    otherPlayerAccounts.Add(playerAccount);
                }
            }

            return otherPlayerAccounts;
        }

        private static IList<AccessTokenOwner> GetOnlineOwners(IList<OnlinePlayer> onlinePlayers)
        {
            IList<AccessTokenOwner> onlineOwners = new List<AccessTokenOwner>();
            foreach (OnlinePlayer onlinePlayer in onlinePlayers)
            {
                onlineOwners.Add(onlinePlayer.AccessTokenOwner);
            }

            return onlineOwners;
        }
    }
}
