using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Application.UseCases.SocialCommunication;
using GinRummy.Domain.Entities.Gameplay.MatchSessions;
using GinRummy.Domain.Entities.PlayerModeration.ProhibitedWords;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using GinRummy.Domain.Entities.PlayerModeration.Sanctions;
using GinRummy.Domain.Entities.SocialCommunication;
using GinRummy.Domain.Ports.PlayerModeration;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.PlayerModeration
{
    public class ReportMessageUseCase : IReportMessageUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly ChatHistory _chatHistory;
        private readonly ReportTimeLimits _reportTimeLimits;
        private readonly ConcurrentDictionary<Guid, bool> _reportedMessageIds;

        public ReportMessageUseCase(Func<IUnitOfWork> unitOfWorkFactory, ChatHistory chatHistory, ReportTimeLimits reportTimeLimits)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _chatHistory = chatHistory ?? throw new ArgumentNullException(nameof(chatHistory));
            _reportTimeLimits = reportTimeLimits ?? throw new ArgumentNullException(nameof(reportTimeLimits));
            _reportedMessageIds = new ConcurrentDictionary<Guid, bool>();
        }

        public event EventHandler<Report> WarningRecorded;

        public event EventHandler<Sanction> SanctionRecorded;

        public event EventHandler<PermanentBan> PermanentBanRecorded;

        public ReportMessageResult ReportMessage(int reporterId, Guid messageId)
        {
            ReportMessageResult reportMessageResult = ReportMessageResult.TooManyReportsPerMinute;
            if (_reportTimeLimits.CanSendAnotherReport(reporterId))
            {
                DateTime reportedAt = _reportTimeLimits.RegisterSentReport(reporterId);
                reportMessageResult = ReportMessageResult.MessageNotFound;
                SentChatMessage sentChatMessage = _chatHistory.FindMessageById(messageId);
                if (sentChatMessage != null)
                {
                    reportMessageResult = ReportFoundMessage(reporterId, sentChatMessage, reportedAt);
                }
            }

            return reportMessageResult;
        }

        private ReportMessageResult ReportFoundMessage(int reporterId, SentChatMessage sentChatMessage, DateTime reportedAt)
        {
            ReportMessageResult reportMessageResult;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                reportMessageResult = CheckReport(unitOfWork, reporterId, sentChatMessage);
                bool isAccepted = reportMessageResult == ReportMessageResult.Accepted ? true : false;
                if (isAccepted && !_reportedMessageIds.TryAdd(sentChatMessage.MessageId, true))
                {
                    reportMessageResult = ReportMessageResult.AlreadyReported;
                }

                if (reportMessageResult == ReportMessageResult.Accepted)
                {
                    Report report;
                    Sanction sanction;
                    PermanentBan permanentBan;
                    try
                    {
                        report = CreateReport(reporterId, sentChatMessage);
                        Warning warning = RecordReport(unitOfWork.ModerationRepository, report, reportedAt);
                        sanction = RecordSanctionIfDue(unitOfWork.ModerationRepository, warning, sentChatMessage.Channel);
                        permanentBan = RecordPermanentBanIfDue(unitOfWork.ModerationRepository, sanction);
                        unitOfWork.Commit();
                    }
                    catch (Exception)
                    {
                        bool wasReported;
                        _reportedMessageIds.TryRemove(sentChatMessage.MessageId, out wasReported);
                        throw;
                    }

                    AnnounceRecordedConsequences(report, sanction, permanentBan);
                }
            }

            return reportMessageResult;
        }

        private void AnnounceRecordedConsequences(Report report, Sanction sanction, PermanentBan permanentBan)
        {
            WarningRecorded?.Invoke(this, report);
            if (sanction != null)
            {
                SanctionRecorded?.Invoke(this, sanction);
            }

            if (permanentBan != null)
            {
                PermanentBanRecorded?.Invoke(this, permanentBan);
            }
        }

        private static ReportMessageResult CheckReport(IUnitOfWork unitOfWork, int reporterId, SentChatMessage sentChatMessage)
        {
            int authorId = sentChatMessage.AuthorPlayerAccount.PlayerAccountId;
            bool isVisibleToReporter = IsVisibleToReporter(unitOfWork, reporterId, sentChatMessage);
            ReportMessageResult reportMessageResult = ReportRules.CheckReportedMessage(reporterId, authorId, isVisibleToReporter);
            if (reportMessageResult == ReportMessageResult.Accepted)
            {
                IList<ProhibitedWord> prohibitedWords = unitOfWork.ModerationRepository.GetProhibitedWords();
                reportMessageResult = ReportRules.CheckReportedContent(sentChatMessage.Content, prohibitedWords);
            }

            return reportMessageResult;
        }

        private static bool IsVisibleToReporter(IUnitOfWork unitOfWork, int reporterId, SentChatMessage sentChatMessage)
        {
            bool isVisibleToReporter;
            switch (sentChatMessage.Channel)
            {
                case MessageChannel.Match:
                    isVisibleToReporter = IsInReporterMatch(unitOfWork, reporterId, sentChatMessage.MatchSessionId);
                    break;
                case MessageChannel.Friend:
                    isVisibleToReporter = sentChatMessage.AddresseePlayerAccount.PlayerAccountId == reporterId ? true : false;
                    break;
                default:
                    isVisibleToReporter = true;
                    break;
            }

            return isVisibleToReporter;
        }

        private static bool IsInReporterMatch(IUnitOfWork unitOfWork, int reporterId, int? matchSessionId)
        {
            MatchSession matchSession = unitOfWork.MatchRepository.FindMatchSessionInProgressByPlayerAccountId(reporterId);

            return (matchSession != null) && (matchSession.MatchSessionId == matchSessionId) ? true : false;
        }

        private static Report CreateReport(int reporterId, SentChatMessage sentChatMessage)
        {
            ReportedMessage reportedMessage = new ReportedMessage(sentChatMessage.Content, sentChatMessage.SentAt, sentChatMessage.Channel);

            return new Report(reporterId, sentChatMessage.AuthorPlayerAccount.PlayerAccountId, reportedMessage);
        }

        private static Warning RecordReport(IModerationRepository moderationRepository, Report report, DateTime reportedAt)
        {
            moderationRepository.AddReport(report);
            Warning warning = new Warning(report.ReportedPlayerAccountId, report.ReportId, reportedAt);
            moderationRepository.AddWarning(warning);

            return warning;
        }

        private static Sanction RecordSanctionIfDue(IModerationRepository moderationRepository, Warning warning, MessageChannel origin)
        {
            Sanction sanction = null;
            int warningsCount = moderationRepository.GetWarningsOf(warning.PlayerAccountId).Count;
            if (SanctionRules.IsSanctionDue(warningsCount))
            {
                IList<Sanction> sanctions = moderationRepository.GetSanctionsOf(warning.PlayerAccountId);
                SanctionSchedule sanctionSchedule = SanctionSchedule.ScheduleAfter(warning.IssuedAt, sanctions.FirstOrDefault());
                sanction = new Sanction(warning, origin, sanctionSchedule);
                moderationRepository.AddSanction(sanction);
            }

            return sanction;
        }

        private static PermanentBan RecordPermanentBanIfDue(IModerationRepository moderationRepository, Sanction sanction)
        {
            PermanentBan permanentBan = null;
            if (sanction != null)
            {
                int sanctionsCount = moderationRepository.GetSanctionsOf(sanction.PlayerAccountId).Count;
                if (SanctionRules.IsPermanentBanDue(sanctionsCount))
                {
                    permanentBan = new PermanentBan(sanction, sanction.CreatedAt);
                    moderationRepository.AddPermanentBan(permanentBan);
                }
            }

            return permanentBan;
        }
    }
}
