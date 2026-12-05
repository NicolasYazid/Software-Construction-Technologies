using System.Collections.Generic;

using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Entities.PlayerCustomization;

namespace GinRummy.Domain.Ports.Accounts.PlayerAccounts
{
    public interface IPlayerAccountRepository
    {
        PlayerAccount FindByEmail(string email);

        PlayerAccount FindByPlayerAccountId(int playerAccountId);

        void Add(PlayerAccount newAccount);

        void AddProfile(PlayerProfile newProfile);

        void AddStatistics(PlayerStatistics newPlayerStatistics);

        PlayerProfile FindProfile(int playerAccountId);

        PlayerAccount FindByPublicTag(int publicTag);

        IList<PlayerAccount> GetAllPlayers();

        PlayerStatistics FindStatistics(int playerAccountId);

        void AddSocialMedia(SocialMedia newLink);

        void RemoveSocialMedia(SocialMedia link);
    }
}
