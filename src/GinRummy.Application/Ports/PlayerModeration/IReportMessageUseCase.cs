using System;

using GinRummy.Domain.Entities.PlayerModeration.Reports;

namespace GinRummy.Application.Ports.PlayerModeration
{
    public interface IReportMessageUseCase
    {
        ReportMessageResult ReportMessage(int reporterId, Guid messageId);
    }
}
