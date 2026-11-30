using System;
using System.ServiceModel;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Contracts.Services.PlayerModeration;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.PlayerModeration;
using Microsoft.Extensions.Logging;

namespace GinRummy.Services.Services.PlayerModeration
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall)]
    public class PlayerModerationService : IPlayerModerationService
    {
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IReportMessageUseCase _reportMessageUseCase;
        private readonly ILogger<PlayerModerationService> _logger;

        public PlayerModerationService(
            AccountAccessPolicy accessPolicy,
            IReportMessageUseCase reportMessageUseCase,
            ILogger<PlayerModerationService> logger)
        {
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _reportMessageUseCase = reportMessageUseCase ?? throw new ArgumentNullException(nameof(reportMessageUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void ReportMessage(string accessToken, Guid messageId)
        {
            int reporterId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ReportMessageResult reportMessageResult = _reportMessageUseCase.ReportMessage(reporterId, messageId);
            _logger.LogInformation(
                "The report of player {ReporterId} ended as {ReportMessageResult}.",
                reporterId,
                reportMessageResult);
        }
    }
}
