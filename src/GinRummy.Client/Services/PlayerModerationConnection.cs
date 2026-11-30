using System;
using System.ServiceModel;
using System.Threading;

using GinRummy.Client.PlayerModerationServiceReference;
using Microsoft.Extensions.Logging;

namespace GinRummy.Client.Services
{
    [CallbackBehavior(UseSynchronizationContext = false)]
    public sealed class PlayerModerationConnection : IPlayerModerationServiceCallback
    {
        private readonly Func<InstanceContext, IPlayerModerationService> _playerModerationServiceFactory;
        private readonly ILogger<PlayerModerationConnection> _logger;
        private readonly SynchronizationContext _screenContext;
        private IPlayerModerationService _playerModerationService;

        public PlayerModerationConnection(
            Func<InstanceContext, IPlayerModerationService> playerModerationServiceFactory,
            ILogger<PlayerModerationConnection> logger)
        {
            _playerModerationServiceFactory = playerModerationServiceFactory
                ?? throw new ArgumentNullException(nameof(playerModerationServiceFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _screenContext = SynchronizationContext.Current ?? new SynchronizationContext();
        }

        public event EventHandler<PlayerModerationEvent> PlayerModerationEventReceived;

        public bool Start(string accessToken)
        {
            if (accessToken == null)
            {
                throw new ArgumentNullException(nameof(accessToken));
            }

            bool isSubscribed = false;
            IPlayerModerationService playerModerationService = _playerModerationServiceFactory(new InstanceContext(this));
            ICommunicationObject communicationObject = (ICommunicationObject)playerModerationService;
            try
            {
                playerModerationService.SubscribeToPlayerModeration(accessToken);
                communicationObject.Faulted += HandleChannelFaulted;
                _playerModerationService = playerModerationService;
                isSubscribed = true;
            }
            catch (FaultException<ServiceFault> ex)
            {
                communicationObject.Abort();
                _logger.LogWarning(
                    ex,
                    "The server refused to subscribe the player to the moderation notices with the fault {FaultCode}.",
                    ex.Detail.Code);
            }
            catch (FaultException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The server could not subscribe the player to the moderation notices.");
            }
            catch (CommunicationException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The moderation service could not be reached to subscribe the player.");
            }
            catch (TimeoutException ex)
            {
                communicationObject.Abort();
                _logger.LogError(ex, "The moderation service timed out while subscribing the player.");
            }

            return isSubscribed;
        }

        public bool ReportMessage(string accessToken, Guid messageId)
        {
            if (accessToken == null)
            {
                throw new ArgumentNullException(nameof(accessToken));
            }

            bool isReportSent = false;
            if (_playerModerationService != null)
            {
                isReportSent = CallReportMessage(accessToken, messageId);
            }

            return isReportSent;
        }

        public void Stop()
        {
            if (_playerModerationService == null)
            {
                return;
            }

            IPlayerModerationService playerModerationService = _playerModerationService;
            _playerModerationService = null;
            ICommunicationObject communicationObject = (ICommunicationObject)playerModerationService;
            try
            {
                playerModerationService.UnsubscribeFromPlayerModeration();
                communicationObject.Close();
            }
            catch (CommunicationException ex)
            {
                communicationObject.Abort();
                _logger.LogWarning(ex, "The channel of the moderation notices did not close cleanly.");
            }
            catch (TimeoutException ex)
            {
                communicationObject.Abort();
                _logger.LogWarning(ex, "The channel of the moderation notices took too long to close.");
            }
        }

        public void OnPlayerModerationEvent(PlayerModerationEvent playerModerationEvent)
        {
            if (playerModerationEvent == null)
            {
                throw new ArgumentNullException(nameof(playerModerationEvent));
            }

            _screenContext.Post(state => PlayerModerationEventReceived?.Invoke(this, playerModerationEvent), null);
        }

        private bool CallReportMessage(string accessToken, Guid messageId)
        {
            bool isReportSent = false;
            try
            {
                _playerModerationService.ReportMessage(accessToken, messageId);
                isReportSent = true;
            }
            catch (FaultException<ServiceFault> ex)
            {
                _logger.LogWarning(ex, "The server refused the report of a message with the fault {FaultCode}.", ex.Detail.Code);
            }
            catch (FaultException ex)
            {
                _logger.LogError(ex, "The server could not record the report of a message.");
            }
            catch (CommunicationException ex)
            {
                _logger.LogError(ex, "The moderation service could not be reached to report a message.");
            }
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, "The moderation service timed out while reporting a message.");
            }

            return isReportSent;
        }

        private void HandleChannelFaulted(object sender, EventArgs e)
        {
            _logger.LogWarning("The channel of the moderation notices failed, so the warnings and bans no longer arrive.");
        }
    }
}
