using System;
using System.ServiceModel;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.PlayerModeration;
using GinRummy.Domain;
using GinRummy.Services.Services.Shared;
using Microsoft.Extensions.Logging;

namespace GinRummy.Services.Services.PlayerModeration
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class ModerationService : IModerationService
    {
        private readonly IReportMessageUseCase _reportMessageUseCase;
        private readonly ILogger<ModerationService> _logger;

        public ModerationService(IReportMessageUseCase reportMessageUseCase, ILogger<ModerationService> logger)
        {
            _reportMessageUseCase = reportMessageUseCase ?? throw new ArgumentNullException(nameof(reportMessageUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void ReportMessage(string accessToken, int chatMessageId)
        {
            bool isReported;
            try
            {
                isReported = _reportMessageUseCase.ReportMessage(accessToken, chatMessageId);
            }
            catch (InvalidAccessTokenException ex)
            {
                _logger.LogWarning(ex, "A client tried to report a message with an access token that is not valid.");
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.SessionExpired);
            }

            if (!isReported)
            {
                _logger.LogInformation("The chat no longer keeps the message {ChatMessageId}.", chatMessageId);
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.MessageNotFound);
            }
        }
    }
}
