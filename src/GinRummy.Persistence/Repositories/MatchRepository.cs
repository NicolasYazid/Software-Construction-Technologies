using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using GinRummy.Domain.Entities.Gameplay.MatchHistories;
using GinRummy.Domain.Entities.Gameplay.MatchSessions;
using GinRummy.Domain.Ports.Gameplay;
using GinRummy.Persistence.Persistence;

namespace GinRummy.Persistence.Repositories
{
    public class MatchRepository : IMatchRepository
    {
        private readonly GinRummyContext _context;

        public MatchRepository(GinRummyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public MatchSession FindById(int matchSessionId)
        {
            return _context.MatchSessions
                .Include(matchSession => matchSession.Participants)
                .FirstOrDefault(matchSession => matchSession.MatchSessionId == matchSessionId);
        }

        public MatchSession FindMatchSessionInProgressByPlayerAccountId(int playerAccountId)
        {
            string finished = MatchState.Finished.ToString();

            return _context.MatchSessions
                .Include(matchSession => matchSession.Participants)
                .Where(matchSession => matchSession.MatchStateName != finished)
                .FirstOrDefault(matchSession => matchSession.Participants
                    .Any(participant => participant.PlayerAccountId == playerAccountId));
        }

        public MatchSession FindOpenByGuestSessionId(int guestSessionId)
        {
            string finished = MatchState.Finished.ToString();

            return _context.MatchSessions
                .Include(matchSession => matchSession.Participants)
                .Where(matchSession => matchSession.MatchStateName != finished)
                .FirstOrDefault(matchSession => matchSession.Participants.Any(participant => participant.GuestSessionId == guestSessionId));
        }

        public MatchSession FindActiveMatchSessionByPlayerAccountId(int playerAccountId)
        {
            return QueryActiveMatchSessions()
                .OrderByDescending(matchSession => matchSession.MatchSessionId)
                .FirstOrDefault(matchSession => matchSession.Participants
                    .Any(participant => participant.PlayerAccountId == playerAccountId));
        }

        public IList<MatchSession> GetActiveMatchSessions()
        {
            return QueryActiveMatchSessions().ToList();
        }

        public void Add(MatchSession newMatchSession)
        {
            _context.MatchSessions.Add(newMatchSession);
            _context.SaveChanges();
        }

        public void AddParticipant(MatchParticipant newParticipant)
        {
            _context.MatchParticipants.Add(newParticipant);
            _context.SaveChanges();
        }

        public void AddHistory(MatchHistory newEntry)
        {
            _context.MatchHistories.Add(newEntry);
            _context.SaveChanges();
        }

        public IList<MatchHistory> GetHistoryOf(int playerAccountId)
        {
            return _context.MatchHistories
                .Include(history => history.Opponent.PlayerProfile)
                .Where(history => history.PlayerAccountId == playerAccountId)
                .OrderByDescending(history => history.PlayedAt)
                .ThenByDescending(history => history.MatchId)
                .ToList();
        }

        private IQueryable<MatchSession> QueryActiveMatchSessions()
        {
            string inProgress = MatchState.InProgress.ToString();
            string paused = MatchState.Paused.ToString();

            return _context.MatchSessions
                .Include(matchSession => matchSession.Participants)
                .Where(matchSession => (matchSession.MatchStateName == inProgress) || (matchSession.MatchStateName == paused));
        }
    }
}
