using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.PlayerCareer.Ranks;
using GinRummy.Domain.Entities.PlayerCareer.Statistics;
using GinRummy.Domain.Ports.PlayerCareer;
using GinRummy.Persistence.Persistence;

namespace GinRummy.Persistence.Repositories
{
    /// <summary>
    /// Fulfils IRankingRepository using Entity Framework against GinRummy_Dev. By default,
    /// opens a short-lived context per operation; optionally reuses a context someone else
    /// already opened, so it can be read inside a unit of work.
    /// </summary>
    public class RankingRepository : IRankingRepository
    {
        private readonly string _connectionStringName;
        private readonly GinRummyContext _sharedContext;

        /// <summary>
        /// Builds the repository against the given connection string entry.
        /// </summary>
        /// <param name="connectionStringName">Name of the entry in App.config.</param>
        /// <exception cref="ArgumentNullException">Thrown when the name is null.</exception>
        public RankingRepository(string connectionStringName)
        {
            _connectionStringName = connectionStringName
                ?? throw new ArgumentNullException(nameof(connectionStringName));
        }

        /// <summary>
        /// Builds the repository so that every operation runs on a context someone else
        /// already opened. The caller stays responsible for disposing that context.
        /// </summary>
        /// <param name="sharedContext">Context to reuse instead of opening a new one.</param>
        /// <exception cref="ArgumentNullException">Thrown when the context is null.</exception>
        public RankingRepository(GinRummyContext sharedContext)
        {
            _sharedContext = sharedContext ?? throw new ArgumentNullException(nameof(sharedContext));
        }

        /// <summary>
        /// Gets every player's stats ordered from the highest score to the lowest.
        /// </summary>
        /// <returns>The ranked stats.</returns>
        public IList<PlayerStatistics> GetStatisticsRankedByScore()
        {
            IList<PlayerStatistics> rankedPlayerStatistics;
            if (_sharedContext != null)
            {
                rankedPlayerStatistics = ReadStatisticsRankedByScore(_sharedContext);
            }
            else
            {
                using (GinRummyContext context = new GinRummyContext(_connectionStringName))
                {
                    rankedPlayerStatistics = ReadStatisticsRankedByScore(context);
                }
            }

            return rankedPlayerStatistics;
        }

        /// <summary>
        /// Gets the username of every player by the identifier of its account. Only the identifier and
        /// the username are read, never the rest of the account.
        /// </summary>
        /// <returns>The usernames by player account identifier.</returns>
        public IDictionary<int, string> GetUsernamesByPlayerAccountId()
        {
            IDictionary<int, string> usernames;
            if (_sharedContext != null)
            {
                usernames = ReadUsernamesByPlayerAccountId(_sharedContext);
            }
            else
            {
                using (GinRummyContext context = new GinRummyContext(_connectionStringName))
                {
                    usernames = ReadUsernamesByPlayerAccountId(context);
                }
            }

            return usernames;
        }

        /// <summary>
        /// Gets the full rank catalog, used to resolve which rank a score belongs to.
        /// </summary>
        /// <returns>The ranks.</returns>
        public IList<Rank> GetAllRanks()
        {
            IList<Rank> ranks;
            if (_sharedContext != null)
            {
                ranks = _sharedContext.Ranks.ToList();
            }
            else
            {
                using (GinRummyContext context = new GinRummyContext(_connectionStringName))
                {
                    ranks = context.Ranks.ToList();
                }
            }

            return ranks;
        }

        public IList<PlayerStatistics> GetStatisticsOfPlayers(IList<int> playerAccountIds)
        {
            if (playerAccountIds == null)
            {
                throw new ArgumentNullException(nameof(playerAccountIds));
            }

            IList<PlayerStatistics> playersStatistics;
            if (_sharedContext != null)
            {
                playersStatistics = ReadStatisticsOfPlayers(_sharedContext, playerAccountIds);
            }
            else
            {
                using (GinRummyContext context = new GinRummyContext(_connectionStringName))
                {
                    playersStatistics = ReadStatisticsOfPlayers(context, playerAccountIds);
                }
            }

            return playersStatistics;
        }

        public IDictionary<int, string> GetUsernamesOfPlayers(IList<int> playerAccountIds)
        {
            if (playerAccountIds == null)
            {
                throw new ArgumentNullException(nameof(playerAccountIds));
            }

            IDictionary<int, string> usernames;
            if (_sharedContext != null)
            {
                usernames = ReadUsernamesOfPlayers(_sharedContext, playerAccountIds);
            }
            else
            {
                using (GinRummyContext context = new GinRummyContext(_connectionStringName))
                {
                    usernames = ReadUsernamesOfPlayers(context, playerAccountIds);
                }
            }

            return usernames;
        }

        public IDictionary<int, int> GetPublicTagsOfPlayers(IList<int> playerAccountIds)
        {
            if (playerAccountIds == null)
            {
                throw new ArgumentNullException(nameof(playerAccountIds));
            }

            IDictionary<int, int> publicTags;
            if (_sharedContext != null)
            {
                publicTags = ReadPublicTagsOfPlayers(_sharedContext, playerAccountIds);
            }
            else
            {
                using (GinRummyContext context = new GinRummyContext(_connectionStringName))
                {
                    publicTags = ReadPublicTagsOfPlayers(context, playerAccountIds);
                }
            }

            return publicTags;
        }

        private static IList<PlayerStatistics> ReadStatisticsRankedByScore(GinRummyContext context)
        {
            IList<PlayerStatistics> rankedPlayerStatistics = context.PlayerStatistics
                .OrderByDescending(playerStatistics => playerStatistics.Score)
                .ToList();

            return rankedPlayerStatistics;
        }

        // The query reads the identifier and the username only, so the email and the password hash
        // of the account are never read.
        private static IDictionary<int, string> ReadUsernamesByPlayerAccountId(GinRummyContext context)
        {
            IDictionary<int, string> usernames = context.PlayerAccounts
                .Select(account => new { account.PlayerAccountId, account.Username })
                .ToList()
                .ToDictionary(row => row.PlayerAccountId, row => row.Username);

            return usernames;
        }

        private static IList<PlayerStatistics> ReadStatisticsOfPlayers(GinRummyContext context, IList<int> playerAccountIds)
        {
            List<int> searchedPlayerAccountIds = new List<int>(playerAccountIds);
            IList<PlayerStatistics> playersStatistics = context.PlayerStatistics
                .Where(playerStatistics => searchedPlayerAccountIds.Contains(playerStatistics.PlayerAccountId))
                .ToList();

            return playersStatistics;
        }

        private static IDictionary<int, string> ReadUsernamesOfPlayers(GinRummyContext context, IList<int> playerAccountIds)
        {
            List<int> searchedPlayerAccountIds = new List<int>(playerAccountIds);
            IDictionary<int, string> usernames = context.PlayerAccounts
                .Where(account => searchedPlayerAccountIds.Contains(account.PlayerAccountId))
                .Select(account => new { account.PlayerAccountId, account.Username })
                .ToList()
                .ToDictionary(row => row.PlayerAccountId, row => row.Username);

            return usernames;
        }

        private static IDictionary<int, int> ReadPublicTagsOfPlayers(GinRummyContext context, IList<int> playerAccountIds)
        {
            List<int> searchedPlayerAccountIds = new List<int>(playerAccountIds);
            IDictionary<int, int> publicTags = context.PlayerAccounts
                .Where(account => searchedPlayerAccountIds.Contains(account.PlayerAccountId))
                .Select(account => new { account.PlayerAccountId, account.PublicTag })
                .ToList()
                .ToDictionary(row => row.PlayerAccountId, row => row.PublicTag);

            return publicTags;
        }
    }
}
