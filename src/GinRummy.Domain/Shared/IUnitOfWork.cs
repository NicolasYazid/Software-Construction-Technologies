using System;

using GinRummy.Domain.Ports.Accounts.Guests;
using GinRummy.Domain.Ports.Accounts.PlayerAccounts;
using GinRummy.Domain.Ports.Accounts.VerificationCodes;
using GinRummy.Domain.Ports.DirectDuel;
using GinRummy.Domain.Ports.Friendships;
using GinRummy.Domain.Ports.Gameplay;
using GinRummy.Domain.Ports.PlayerCareer;
using GinRummy.Domain.Ports.PlayerModeration;
using GinRummy.Domain.Ports.PlayerPreferences;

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

        IChallengeRepository ChallengeRepository { get; }

        IMatchRepository MatchRepository { get; }

        IRankingRepository RankingRepository { get; }

        void Commit();

        void Rollback();
    }
}
