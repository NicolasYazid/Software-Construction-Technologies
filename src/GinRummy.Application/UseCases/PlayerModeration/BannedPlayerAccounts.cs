using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GinRummy.Application.UseCases.PlayerModeration
{
    public class BannedPlayerAccounts
    {
        private readonly ConcurrentDictionary<int, bool> _bannedPlayerAccountIds;

        public BannedPlayerAccounts(IEnumerable<int> bannedPlayerAccountIds)
        {
            if (bannedPlayerAccountIds == null)
            {
                throw new ArgumentNullException(nameof(bannedPlayerAccountIds));
            }

            _bannedPlayerAccountIds = new ConcurrentDictionary<int, bool>();
            foreach (int bannedPlayerAccountId in bannedPlayerAccountIds)
            {
                AddPlayer(bannedPlayerAccountId);
            }
        }

        public void AddPlayer(int playerAccountId)
        {
            _bannedPlayerAccountIds.TryAdd(playerAccountId, true);
        }

        public bool IsBanned(int playerAccountId)
        {
            return _bannedPlayerAccountIds.ContainsKey(playerAccountId);
        }
    }
}
