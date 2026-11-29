using System.Collections.Generic;

using GinRummy.Application.UseCases.PlayerPresence;
using GinRummy.Contracts.DataContracts.PlayerPresence;
using GinRummy.Domain.Entities.PlayerPresence;
using GinRummy.Services.Mappers.PlayerCustomization;

namespace GinRummy.Services.Mappers.PlayerPresence
{
    public static class PlayerPresenceMapper
    {
        public static PlayerPresenceReport MapToPlayerPresenceReport(PlayersByStatus lists)
        {
            PlayerPresenceReport report = new PlayerPresenceReport
            {
                AllOnlinePlayers = MapToPlayerPresences(lists.AllOnlinePlayers, PlayerPresenceState.Online, lists.AllOnlineFriends),
                AllOfflinePlayers = MapToPlayerPresences(lists.AllOfflinePlayers, PlayerPresenceState.Offline, lists.AllOfflineFriends),
                AllOnlineFriends = MapToPlayerPresences(lists.AllOnlineFriends, PlayerPresenceState.Online, lists.AllOnlineFriends),
                AllOfflineFriends = MapToPlayerPresences(lists.AllOfflineFriends, PlayerPresenceState.Offline, lists.AllOfflineFriends)
            };

            return report;
        }

        public static Contracts.DataContracts.PlayerPresence.PlayerPresence MapToPlayerPresence(
            RankedPlayer player,
            PlayerPresenceState playerPresenceState,
            bool isFriend)
        {
            Contracts.DataContracts.PlayerPresence.PlayerPresence presence = new Contracts.DataContracts.PlayerPresence.PlayerPresence
            {
                Username = player.DisplayName,
                PublicTag = player.PublicTag,
                Status = MapToPresenceStatus(playerPresenceState),
                IsFriend = isFriend,
                IsGuest = player.IsGuest,
                GuestSessionId = player.AccessTokenOwner.GuestSessionId,
                RankName = PlayerProfileMapper.ResolveRankName(player.Rank),
                Score = player.Score
            };

            return presence;
        }

        private static List<Contracts.DataContracts.PlayerPresence.PlayerPresence> MapToPlayerPresences(
            IList<RankedPlayer> players,
            PlayerPresenceState playerPresenceState,
            IList<RankedPlayer> friends)
        {
            List<Contracts.DataContracts.PlayerPresence.PlayerPresence> presences
                = new List<Contracts.DataContracts.PlayerPresence.PlayerPresence>();
            foreach (RankedPlayer player in players)
            {
                bool isFriend = friends.Contains(player);
                presences.Add(MapToPlayerPresence(player, playerPresenceState, isFriend));
            }

            return presences;
        }

        private static PresenceStatus MapToPresenceStatus(PlayerPresenceState playerPresenceState)
        {
            PresenceStatus mappedStatus = PresenceStatus.Offline;
            if (playerPresenceState == PlayerPresenceState.Online)
            {
                mappedStatus = PresenceStatus.Online;
            }

            return mappedStatus;
        }
    }
}
