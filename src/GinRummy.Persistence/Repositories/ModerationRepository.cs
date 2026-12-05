using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using GinRummy.Domain.Entities.PlayerModeration.ProhibitedWords;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Ports.PlayerModeration;
using GinRummy.Persistence.Persistence;

namespace GinRummy.Persistence.Repositories
{
    /// <summary>
    /// Fulfils IModerationRepository using Entity Framework against GinRummy_Dev. It always runs
    /// on the context of the unit of work that created it, so its changes share that unit's
    /// transaction.
    /// </summary>
    public class ModerationRepository : IModerationRepository
    {
        private readonly GinRummyContext _context;

        /// <summary>
        /// Builds the repository on a context someone else opened. The caller stays responsible
        /// for disposing that context.
        /// </summary>
        /// <param name="context">Context to run every operation on.</param>
        /// <exception cref="ArgumentNullException">Thrown when the context is null.</exception>
        public ModerationRepository(GinRummyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Adds a new warning and persists it immediately.
        /// </summary>
        /// <param name="newWarning">Warning to create.</param>
        public void AddWarning(Warning newWarning)
        {
            _context.Warnings.Add(newWarning);
            _context.SaveChanges();
        }

        /// <summary>
        /// Adds a new report and persists it immediately.
        /// </summary>
        /// <param name="newReport">Report to create.</param>
        public void AddReport(Report newReport)
        {
            _context.Reports.Add(newReport);
            _context.SaveChanges();
        }

        /// <summary>
        /// Gets every warning a player has received.
        /// </summary>
        /// <param name="playerAccountId">Player whose warnings are wanted.</param>
        /// <returns>The warnings, most recent first.</returns>
        public IList<Warning> GetWarningsOf(int playerAccountId)
        {
            return _context.Warnings
                .Where(warning => warning.PlayerAccountId == playerAccountId)
                .OrderByDescending(warning => warning.IssuedAt)
                .ToList();
        }

        public void AddSanction(Sanction newSanction)
        {
            _context.Sanctions.Add(newSanction);
            _context.SaveChanges();
        }

        public void AddPermanentBan(PermanentBan newPermanentBan)
        {
            _context.PermanentBans.Add(newPermanentBan);
            _context.SaveChanges();
        }

        public IList<Sanction> GetSanctionsOf(int playerAccountId)
        {
            return _context.Sanctions
                .Where(sanction => sanction.PlayerAccountId == playerAccountId)
                .OrderByDescending(sanction => sanction.StartsAt)
                .ToList();
        }

        public PermanentBan FindPermanentBanOf(int playerAccountId)
        {
            return _context.PermanentBans.FirstOrDefault(permanentBan => permanentBan.PlayerAccountId == playerAccountId);
        }

        public IList<int> GetBannedPlayerAccountIds()
        {
            return _context.PermanentBans
                .Select(permanentBan => permanentBan.PlayerAccountId)
                .ToList();
        }

        /// <summary>
        /// Gets the prohibited words with the locales each one applies to.
        /// </summary>
        /// <returns>The prohibited words.</returns>
        public IList<ProhibitedWord> GetProhibitedWords()
        {
            return _context.ProhibitedWords
                .Include(word => word.Locales)
                .ToList();
        }
    }
}
