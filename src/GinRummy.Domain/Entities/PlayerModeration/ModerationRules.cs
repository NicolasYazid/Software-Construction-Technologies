using System;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Domain.Entities.SocialCommunication;

namespace GinRummy.Domain.Entities.PlayerModeration
{
    public static class ModerationRules
    {
        public const int MaxReportsPerPeriod = 12;
        public const int WarningsPerSanction = 3;
        public const int SanctionsPerPermanentBan = 5;
        public const string SanctionReasonKey = "Moderation_SanctionReason";
        public const string SanctionMessageAllChatsKey = "Moderation_SanctionMessageAllChats";
        public const string SanctionMessageLobbyAndMatchKey = "Moderation_SanctionMessageLobbyAndMatch";
        public const string BanReasonKey = "Moderation_BanReason";
        public const string BanMessageKey = "Moderation_BanMessage";
        public static readonly TimeSpan ReportCountingPeriod = TimeSpan.FromMinutes(1);
        public static readonly TimeSpan SanctionDuration = TimeSpan.FromMinutes(5);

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

        public static bool IsSanctionDue(int warningsCount)
        {
            return (warningsCount > 0) && ((warningsCount % WarningsPerSanction) == 0) ? true : false;
        }

        public static bool IsPermanentBanDue(int sanctionsCount)
        {
            return sanctionsCount == SanctionsPerPermanentBan ? true : false;
        }

        public static string FindSanctionMessageKey(MessageChannel origin)
        {
            return origin == MessageChannel.Friend ? SanctionMessageAllChatsKey : SanctionMessageLobbyAndMatchKey;
        }

        public static bool IsChannelBlocked(Sanction sanction, MessageChannel channel)
        {
            if (sanction == null)
            {
                throw new ArgumentNullException(nameof(sanction));
            }

            return (sanction.MessageKey == SanctionMessageAllChatsKey) || (channel != MessageChannel.Friend) ? true : false;
        }
    }
}
