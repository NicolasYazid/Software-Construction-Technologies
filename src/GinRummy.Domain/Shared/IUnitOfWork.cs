using System;

using GinRummy.Domain.Ports.AccountProtection;
using GinRummy.Domain.Ports.Authentication;
using GinRummy.Domain.Ports.DirectDuel;
using GinRummy.Domain.Ports.Friendships;
using GinRummy.Domain.Ports.Gameplay;
using GinRummy.Domain.Ports.PlayerCareer;
using GinRummy.Domain.Ports.PlayerModeration;
using GinRummy.Domain.Ports.PlayerPreferences;
using GinRummy.Domain.Ports.SocialCommunication;

namespace GinRummy.Domain.Shared
{
    public interface IUnitOfWork : IDisposable
    {
        IPlayerPreferencesRepository PlayerPreferencesRepository { get; }

        IPlayerAccountRepository PlayerAccountRepository { get; }

        IVerificationCodeRepository VerificationCodeRepository { get; }

        ILocaleRepository LocaleRepository { get; }

        IGuestSessionRepository GuestSessionRepository { get; }

        IFriendshipRepository FriendshipRepository { get; }

        IModerationRepository ModerationRepository { get; }

        IMessageRepository MessageRepository { get; }

        IChallengeRepository ChallengeRepository { get; }

        IMatchRepository MatchRepository { get; }

        IRankingRepository RankingRepository { get; }

        void Commit();

        void Rollback();
    }
}
