using System;
using System.Collections.Generic;

using GinRummy.Contracts.DataContracts.PlayerCareer;
using GinRummy.Domain.Entities.PlayerCareer.Leaderboards;
using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using ContractLeaderboardType = GinRummy.Contracts.DataContracts.PlayerCareer.LeaderboardType;
using DomainLeaderboardKind = GinRummy.Domain.Entities.PlayerCareer.Leaderboards.LeaderboardKind;

namespace GinRummy.Services.Mappers.PlayerCareer
{
    public static class PlayerRankingMapper
    {
        public static List<PlayerRanking> MapToPlayerRankings(IReadOnlyList<LeaderboardPlayerPosition> leaderboardPositions)
        {
            List<PlayerRanking> rankings = new List<PlayerRanking>();
            foreach (LeaderboardPlayerPosition position in leaderboardPositions)
            {
                rankings.Add(MapToPlayerRanking(position));
            }

            return rankings;
        }

        public static DomainLeaderboardKind MapToDomainLeaderboardKind(ContractLeaderboardType leaderboardType)
        {
            return (DomainLeaderboardKind)Enum.Parse(typeof(DomainLeaderboardKind), leaderboardType.ToString());
        }

        private static PlayerRanking MapToPlayerRanking(LeaderboardPlayerPosition position)
        {
            PlayerRanking ranking = new PlayerRanking
            {
                Position = position.Place,
                PublicTag = position.PublicTag,
                Username = position.Username,
                RankName = ResolveRankName(position.Rank),
                Wins = position.PlayerStatistics.Wins,
                Losses = position.PlayerStatistics.Losses,
                WinRate = position.PlayerStatistics.WinRate
            };

            return ranking;
        }

        private static string ResolveRankName(Rank rank)
        {
            string rankName = string.Empty;
            if (rank != null)
            {
                rankName = rank.Name;
            }

            return rankName;
        }
    }
}
