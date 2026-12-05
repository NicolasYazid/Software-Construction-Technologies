using System.Collections.Generic;

using GinRummy.Domain.Entities.PlayerModeration.ProhibitedWords;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;

namespace GinRummy.Domain.Ports.PlayerModeration
{
    public interface IModerationRepository
    {
        void AddWarning(Warning newWarning);

        void AddReport(Report newReport);

        void AddSanction(Sanction newSanction);

        void AddPermanentBan(PermanentBan newPermanentBan);

        IList<Warning> GetWarningsOf(int playerAccountId);

        IList<Sanction> GetSanctionsOf(int playerAccountId);

        PermanentBan FindPermanentBanOf(int playerAccountId);

        IList<int> GetBannedPlayerAccountIds();

        IList<ProhibitedWord> GetProhibitedWords();
    }
}
