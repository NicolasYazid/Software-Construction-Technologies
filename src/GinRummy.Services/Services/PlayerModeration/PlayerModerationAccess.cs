using System;

using GinRummy.Contracts.Services.PlayerModeration;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Services.Notifiers;

namespace GinRummy.Services.Services.PlayerModeration
{
    public class PlayerModerationAccess
    {
        public PlayerModerationAccess(AccountAccessPolicy accessPolicy, OnlinePlayers<IPlayerModerationCallback> onlinePlayers)
        {
            AccessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            OnlinePlayers = onlinePlayers ?? throw new ArgumentNullException(nameof(onlinePlayers));
        }

        public AccountAccessPolicy AccessPolicy { get; private set; }
        public OnlinePlayers<IPlayerModerationCallback> OnlinePlayers { get; private set; }
    }
}
