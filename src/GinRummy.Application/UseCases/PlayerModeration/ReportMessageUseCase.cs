using System;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.PlayerModeration;
using GinRummy.Domain.Entities.SocialCommunication;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.PlayerModeration
{
    public class ReportMessageUseCase : IReportMessageUseCase
    {
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IReportedMessageSource _reportedMessageSource;

        public ReportMessageUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            AccountAccessPolicy accessPolicy,
            IReportedMessageSource reportedMessageSource)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _reportedMessageSource = reportedMessageSource ?? throw new ArgumentNullException(nameof(reportedMessageSource));
        }

        public bool ReportMessage(string accessToken, int chatMessageId)
        {
            int reporterPlayerAccountId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            Message reportedMessage = _reportedMessageSource.SaveReportedMessage(chatMessageId);
            bool isReported = false;
            if (reportedMessage != null)
            {
                using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
                {
                    Report newReport = new Report(reporterPlayerAccountId, reportedMessage.PlayerAccountId, reportedMessage.MessageId);
                    unitOfWork.ModerationRepository.AddReport(newReport);
                    unitOfWork.Commit();
                }

                isReported = true;
            }

            return isReported;
        }
    }
}
