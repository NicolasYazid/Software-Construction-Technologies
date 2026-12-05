using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerCareer.Leaderboards;

namespace GinRummy.Application.Ports.PlayerCareer
{
    public interface IViewLeaderboardUseCase
    {
        IReadOnlyList<LeaderboardPlayerPosition> GetLeaderboard(int playerId, LeaderboardKind leaderboardKind);
    }
}
