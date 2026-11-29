using System.Data.Entity;

using GinRummy.Domain.Ports.AccountProtection;
using GinRummy.Domain.Ports.Authentication;
using GinRummy.Domain.Ports.DirectDuel;
using GinRummy.Domain.Ports.Friendships;
using GinRummy.Domain.Ports.Gameplay;
using GinRummy.Domain.Ports.PlayerCareer;
using GinRummy.Domain.Ports.PlayerModeration;
using GinRummy.Domain.Ports.PlayerPreferences;
using GinRummy.Domain.Ports.SocialCommunication;
using GinRummy.Domain.Shared;
using GinRummy.Persistence.Repositories;

namespace GinRummy.Persistence.Persistence
{
    public class EntityFrameworkUnitOfWork : IUnitOfWork
    {
        private readonly GinRummyContext _context;
        private readonly DbContextTransaction _transaction;
        private readonly IPlayerPreferencesRepository _playerPreferencesRepository;
        private readonly IPlayerAccountRepository _playerAccountRepository;
        private readonly IVerificationCodeRepository _verificationCodeRepository;
        private readonly ILocaleRepository _localeRepository;
        private readonly IGuestSessionRepository _guestSessionRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IModerationRepository _moderationRepository;
        private readonly IMessageRepository _messageRepository;
        private readonly IChallengeRepository _challengeRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IRankingRepository _rankingRepository;
        private bool _isDisposed;

        public EntityFrameworkUnitOfWork(string connectionStringName)
        {
            _context = new GinRummyContext(connectionStringName);
            _transaction = _context.Database.BeginTransaction();
            _playerPreferencesRepository = new PlayerPreferencesRepository(_context);
            _playerAccountRepository = new PlayerAccountRepository(_context);
            _verificationCodeRepository = new VerificationCodeRepository(_context);
            _localeRepository = new LocaleRepository(_context);
            _guestSessionRepository = new GuestSessionRepository(_context);
            _friendshipRepository = new FriendshipRepository(_context);
            _moderationRepository = new ModerationRepository(_context);
            _messageRepository = new MessageRepository(_context);
            _challengeRepository = new ChallengeRepository(_context);
            _matchRepository = new MatchRepository(_context);
            _rankingRepository = new RankingRepository(_context);
        }

        public IPlayerPreferencesRepository PlayerPreferencesRepository
        {
            get { return _playerPreferencesRepository; }
        }

        public IPlayerAccountRepository PlayerAccountRepository
        {
            get { return _playerAccountRepository; }
        }

        public IVerificationCodeRepository VerificationCodeRepository
        {
            get { return _verificationCodeRepository; }
        }

        public ILocaleRepository LocaleRepository
        {
            get { return _localeRepository; }
        }

        public IGuestSessionRepository GuestSessionRepository
        {
            get { return _guestSessionRepository; }
        }

        public IFriendshipRepository FriendshipRepository
        {
            get { return _friendshipRepository; }
        }

        public IModerationRepository ModerationRepository
        {
            get { return _moderationRepository; }
        }

        public IMessageRepository MessageRepository
        {
            get { return _messageRepository; }
        }

        public IChallengeRepository ChallengeRepository
        {
            get { return _challengeRepository; }
        }

        public IMatchRepository MatchRepository
        {
            get { return _matchRepository; }
        }

        public IRankingRepository RankingRepository
        {
            get { return _rankingRepository; }
        }

        public void Commit()
        {
            _context.SaveChanges();
            _transaction.Commit();
        }

        public void Rollback()
        {
            _transaction.Rollback();
        }

        public void Dispose()
        {
            if (!_isDisposed)
            {
                _transaction.Dispose();
                _context.Dispose();
                _isDisposed = true;
            }
        }
    }
}
