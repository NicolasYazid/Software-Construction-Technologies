using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.PlayerModeration.ProhibitedWords;

namespace GinRummy.Domain.Entities.PlayerModeration.Reports
{
    public static class ReportRules
    {
        public const int MaxReportsPerPeriod = 12;
        public static readonly TimeSpan ReportCountingPeriod = TimeSpan.FromMinutes(1);

        public static ReportMessageResult CheckReportedMessage(int reporterId, int authorId, bool isVisibleToReporter)
        {
            ReportMessageResult reportMessageResult = ReportMessageResult.Accepted;
            if (reporterId == authorId)
            {
                reportMessageResult = ReportMessageResult.OwnMessage;
            }
            else if (!isVisibleToReporter)
            {
                reportMessageResult = ReportMessageResult.MessageNotVisible;
            }

            return reportMessageResult;
        }

        public static ReportMessageResult CheckReportedContent(string content, IEnumerable<ProhibitedWord> prohibitedWords)
        {
            if (prohibitedWords == null)
            {
                throw new ArgumentNullException(nameof(prohibitedWords));
            }

            IEnumerable<string> prohibitedTerms = prohibitedWords.Select(prohibitedWord => prohibitedWord.Term);

            return ProhibitedWordDetector.ContainsProhibitedWord(content, prohibitedTerms)
                ? ReportMessageResult.Accepted
                : ReportMessageResult.NoProhibitedWord;
        }
    }
}
