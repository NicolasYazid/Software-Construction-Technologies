using System.Collections.Generic;

using GinRummy.Domain.Entities.Gameplay.MatchHistories;
using GinRummy.Domain.Entities.Gameplay.MatchSessions;

namespace GinRummy.Domain.Ports.Gameplay
{
    public interface IMatchRepository
    {
        MatchSession FindById(int matchSessionId);

        MatchSession FindMatchSessionInProgressByPlayerAccountId(int playerAccountId);

        MatchSession FindOpenByGuestSessionId(int guestSessionId);

        MatchSession FindActiveMatchSessionByPlayerAccountId(int playerAccountId);

        IList<MatchSession> GetActiveMatchSessions();

        void Add(MatchSession newMatchSession);

        void AddParticipant(MatchParticipant newParticipant);

        void AddHistory(MatchHistory newEntry);

        IList<MatchHistory> GetHistoryOf(int playerAccountId);
    }
}
