using System;
using System.ServiceModel;

using GinRummy.Application.Ports.PlayerModeration;
using GinRummy.Contracts.Services.PlayerModeration;
using GinRummy.Domain.Entities.PlayerModeration.Reports;
using Microsoft.Extensions.Logging;

namespace GinRummy.Services.Services.PlayerModeration
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession)]
    public class PlayerModerationService : IPlayerModerationService
    {
        private readonly PlayerModerationAccess _playerModerationAccess;
        private readonly IReportMessageUseCase _reportMessageUseCase;
        private readonly ILogger<PlayerModerationService> _logger;
        private int _subscribedPlayerId;
        private IPlayerModerationCallback _subscribedCallback;

        public PlayerModerationService(
            PlayerModerationAccess playerModerationAccess,
            IReportMessageUseCase reportMessageUseCase,
            ILogger<PlayerModerationService> logger)
        {
            _playerModerationAccess = playerModerationAccess ?? throw new ArgumentNullException(nameof(playerModerationAccess));
            _reportMessageUseCase = reportMessageUseCase ?? throw new ArgumentNullException(nameof(reportMessageUseCase));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void SubscribeToPlayerModeration(string accessToken)
        {
            int playerId = _playerModerationAccess.AccessPolicy.IdentifyPlayerByAccessToken(accessToken);
            OperationContext context = OperationContext.Current;
            IPlayerModerationCallback callback = context.GetCallbackChannel<IPlayerModerationCallback>();
            _playerModerationAccess.OnlinePlayers.AddPlayer(playerId, callback);
            _subscribedPlayerId = playerId;
            _subscribedCallback = callback;
            context.Channel.Closed += HandleChannelClosed;
            context.Channel.Faulted += HandleChannelFaulted;
        }

        public void ReportMessage(string accessToken, Guid messageId)
        {
            int reporterId = _playerModerationAccess.AccessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ReportMessageResult reportMessageResult = _reportMessageUseCase.ReportMessage(reporterId, messageId);
            _logger.LogInformation(
                "The report of player {ReporterId} ended as {ReportMessageResult}.",
                reporterId,
                reportMessageResult);
        }

        public void UnsubscribeFromPlayerModeration()
        {
            LeavePlayerModeration();
        }

        private void LeavePlayerModeration()
        {
            IPlayerModerationCallback callbackToRemove = _subscribedCallback;
            if (callbackToRemove == null)
            {
                return;
            }

            _subscribedCallback = null;
            _playerModerationAccess.OnlinePlayers.RemovePlayer(_subscribedPlayerId, callbackToRemove);
        }

        private void HandleChannelClosed(object sender, EventArgs e)
        {
            LeavePlayerModeration();
        }

        private void HandleChannelFaulted(object sender, EventArgs e)
        {
            LeavePlayerModeration();
        }
    }
}
