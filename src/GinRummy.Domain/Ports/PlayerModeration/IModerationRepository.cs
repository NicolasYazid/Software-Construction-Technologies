using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerModeration;

namespace GinRummy.Domain.Ports.PlayerModeration
{
    public interface IModerationRepository
    {
        void AddWarning(Warning newWarning);

        void AddReport(Report newReport);

        IList<Warning> GetWarningsOf(int playerAccountId);

        IList<Sanction> GetSanctionsOf(int playerAccountId);

        PermanentBan FindPermanentBanOf(int playerAccountId);

        IList<ProhibitedWord> GetProhibitedWords();
    }
}
