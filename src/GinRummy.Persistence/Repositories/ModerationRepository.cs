using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

using GinRummy.Domain.Entities.PlayerModeration;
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
        /// Finds a sanction reason by its identifier, or null when it does not exist.
        /// </summary>
        /// <param name="reasonBanId">Identifier of the reason.</param>
        /// <returns>The matching reason, or null.</returns>
        public ReasonBan FindReasonBanById(int reasonBanId)
        {
            return _context.ReasonBans
                .Include(reason => reason.Translations)
                .FirstOrDefault(reason => reason.ReasonBanId == reasonBanId);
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
        /// Adds a new ban and persists it immediately, so its identifier is known right
        /// after the call.
        /// </summary>
        /// <param name="newBan">Ban to create.</param>
        public void AddBan(Ban newBan)
        {
            _context.Bans.Add(newBan);
            _context.SaveChanges();
        }

        /// <summary>
        /// Links a warning to the ban it ended up causing and persists the change.
        /// </summary>
        /// <param name="warningId">Warning to update.</param>
        /// <param name="banId">Ban the warning led to.</param>
        /// <exception cref="InvalidOperationException">Thrown when the warning does not exist.</exception>
        public void AssociateWarningWithBan(int warningId, int banId)
        {
            Warning warning = _context.Warnings.FirstOrDefault(found => found.WarningId == warningId);
            if (warning == null)
            {
                throw new InvalidOperationException("The warning does not exist.");
            }

            warning.AssociateWithBan(banId);
            _context.SaveChanges();
        }

        /// <summary>
        /// Gets every ban a player has received, active or not, each with its reason and the
        /// translations of the reason loaded.
        /// </summary>
        /// <param name="playerAccountId">Player whose bans are wanted.</param>
        /// <returns>The bans, most recent first.</returns>
        public IList<Ban> GetBansOf(int playerAccountId)
        {
            return _context.Bans
                .Include(ban => ban.ReasonBan.Translations)
                .Where(ban => ban.PlayerAccountId == playerAccountId)
                .OrderByDescending(ban => ban.IssuedAt)
                .ToList();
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
