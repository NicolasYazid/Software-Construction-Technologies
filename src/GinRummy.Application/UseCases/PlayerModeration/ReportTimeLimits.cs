using System;
using System.Collections.Concurrent;

using GinRummy.Domain.Entities.PlayerModeration;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.PlayerModeration
{
    public class ReportTimeLimits
    {
        private readonly IClock _reportTimesClock;
        private readonly ConcurrentDictionary<int, ConcurrentQueue<DateTime>> _sentReportTimesByReporter;

        public ReportTimeLimits(IClock reportTimesClock)
        {
            _reportTimesClock = reportTimesClock ?? throw new ArgumentNullException(nameof(reportTimesClock));
            _sentReportTimesByReporter = new ConcurrentDictionary<int, ConcurrentQueue<DateTime>>();
        }

        public bool CanSendAnotherReport(int reporterId)
        {
            ConcurrentQueue<DateTime> sentReportTimes = _sentReportTimesByReporter.GetOrAdd(reporterId, new ConcurrentQueue<DateTime>());
            RemoveTimesOutsideCountingPeriod(sentReportTimes);

            return sentReportTimes.Count < ModerationRules.MaxReportsPerPeriod ? true : false;
        }

        public DateTime RegisterSentReport(int reporterId)
        {
            DateTime sentAt = _reportTimesClock.UtcNow;
            _sentReportTimesByReporter.GetOrAdd(reporterId, new ConcurrentQueue<DateTime>()).Enqueue(sentAt);

            return sentAt;
        }

        private void RemoveTimesOutsideCountingPeriod(ConcurrentQueue<DateTime> sentReportTimes)
        {
            DateTime countingPeriodStart = _reportTimesClock.UtcNow.Subtract(ModerationRules.ReportCountingPeriod);
            DateTime oldestSentAt;
            while (sentReportTimes.TryPeek(out oldestSentAt) && (oldestSentAt <= countingPeriodStart))
            {
                sentReportTimes.TryDequeue(out oldestSentAt);
            }
        }
    }
}
