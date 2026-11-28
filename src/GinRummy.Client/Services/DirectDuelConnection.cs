using System;
using System.ServiceModel;
using System.Threading;

using GinRummy.Client.DirectDuelServiceReference;
using Microsoft.Extensions.Logging;

namespace GinRummy.Client.Services
{
    [CallbackBehavior(UseSynchronizationContext = false)]
    public sealed class DirectDuelConnection : IDirectDuelServiceCallback
    {
        private readonly Func<InstanceContext, IDirectDuelService> _serviceFactory;
        private readonly ILogger<DirectDuelConnection> _logger;
        private readonly SynchronizationContext _screenContext;
        private IDirectDuelService _service;

        public DirectDuelConnection(Func<InstanceContext, IDirectDuelService> serviceFactory, ILogger<DirectDuelConnection> logger)
        {
            _serviceFactory = serviceFactory ?? throw new ArgumentNullException(nameof(serviceFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _screenContext = SynchronizationContext.Current ?? new SynchronizationContext();
        }

        // A rival travels as its public tag and its guest session, because only one of the two is set.
        public event EventHandler<Tuple<string, int?, int?>> ChallengeReceived;
        public event EventHandler<Tuple<int?, int?>> ChallengeCancelled;
        public event EventHandler<Tuple<int?, int?>> ChallengeDeclined;
        public event EventHandler ConnectionLost;

        public ServiceFaultCode? LastFaultCode { get; private set; }

        public bool IsConnected
        {
            get
            {
                IDirectDuelService service = _service;

                return (service != null) && (((ICommunicationObject)service).State == CommunicationState.Opened) ? true : false;
            }
        }

        public bool Start(string accessToken)
        {
            IDirectDuelService service = _serviceFactory(new InstanceContext(this));
            ICommunicationObject channel = (ICommunicationObject)service;
            bool isSubscribed = TryCall("subscribe to the challenges", () => service.SubscribeToDirectDuel(accessToken));
            if (isSubscribed)
            {
                channel.Faulted += HandleChannelFaulted;
                _service = service;
            }
            else
            {
                channel.Abort();
            }

            return isSubscribed;
        }

        public ChallengeOutcome? Challenge(string accessToken, int? challengedPublicTag, int? challengedGuestSessionId)
        {
            return CallForOutcome(
                "challenge the player",
                service => service.ChallengePlayer(accessToken, challengedPublicTag, challengedGuestSessionId));
        }

        public bool Cancel(string accessToken)
        {
            return Call("cancel the challenge", service => service.CancelChallenge(accessToken));
        }

        public ChallengeOutcome? Accept(string accessToken, int? challengerPublicTag, int? challengerGuestSessionId)
        {
            return CallForOutcome(
                "accept the challenge",
                service => service.AcceptChallenge(accessToken, challengerPublicTag, challengerGuestSessionId));
        }

        public ChallengeOutcome? Decline(string accessToken, int? challengerPublicTag, int? challengerGuestSessionId)
        {
            return CallForOutcome(
                "decline the challenge",
                service => service.DeclineChallenge(accessToken, challengerPublicTag, challengerGuestSessionId));
        }

        public void Stop()
        {
            IDirectDuelService service = _service;
            if (service == null)
            {
                return;
            }

            _service = null;
            ICommunicationObject channel = (ICommunicationObject)service;
            bool isClosed = TryCall("unsubscribe from the challenges", () =>
            {
                service.UnsubscribeFromDirectDuel();
                channel.Close();
            });
            if (!isClosed)
            {
                channel.Abort();
            }
        }

        public void OnChallengeReceived(string challengerName, int? challengerPublicTag, int? challengerGuestSessionId)
        {
            Tuple<string, int?, int?> challenger = Tuple.Create(challengerName, challengerPublicTag, challengerGuestSessionId);
            _screenContext.Post(state => ChallengeReceived?.Invoke(this, challenger), null);
        }

        public void OnChallengeCancelled(int? challengerPublicTag, int? challengerGuestSessionId)
        {
            Tuple<int?, int?> challenger = Tuple.Create(challengerPublicTag, challengerGuestSessionId);
            _screenContext.Post(state => ChallengeCancelled?.Invoke(this, challenger), null);
        }

        public void OnChallengeDeclined(int? challengedPublicTag, int? challengedGuestSessionId)
        {
            Tuple<int?, int?> challenged = Tuple.Create(challengedPublicTag, challengedGuestSessionId);
            _screenContext.Post(state => ChallengeDeclined?.Invoke(this, challenged), null);
        }

        private bool Call(string operation, Action<IDirectDuelService> call)
        {
            IDirectDuelService service = _service;

            return (service != null) && TryCall(operation, () => call(service)) ? true : false;
        }

        private ChallengeOutcome? CallForOutcome(string operation, Func<IDirectDuelService, ChallengeOutcome> request)
        {
            ChallengeOutcome? outcome = null;
            Call(operation, service => outcome = request(service));

            return outcome;
        }

        private void HandleChannelFaulted(object sender, EventArgs e)
        {
            _logger.LogWarning("The channel of the challenges failed, so no challenge arrives anymore.");
            _screenContext.Post(state => ConnectionLost?.Invoke(this, EventArgs.Empty), null);
        }

        private bool TryCall(string operation, Action call)
        {
            bool isDone = false;
            LastFaultCode = null;
            try
            {
                call();
                isDone = true;
            }
            catch (FaultException<ServiceFault> ex)
            {
                LastFaultCode = ex.Detail.Code;
                _logger.LogWarning(ex, "The server refused to {Operation} with the fault {FaultCode}.", operation, ex.Detail.Code);
            }
            catch (FaultException ex)
            {
                _logger.LogError(ex, "The server could not {Operation}.", operation);
            }
            catch (CommunicationException ex)
            {
                _logger.LogError(ex, "The service could not be reached to {Operation}.", operation);
            }
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, "The service timed out while trying to {Operation}.", operation);
            }

            return isDone;
        }
    }
}