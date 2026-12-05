using System;
using System.Collections.Concurrent;
using System.ServiceModel;
using System.Threading;

using GinRummy.Contracts.DataContracts.PlayerPresence;
using GinRummy.Contracts.Services.PlayerPresence;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Domain.Entities.PlayerPresence;
using Microsoft.Extensions.Logging;

namespace GinRummy.Services.Notifiers
{
    public class PlayerConnection
    {
        private readonly IPlayerPresenceCallback _callback;
        private readonly ILogger<PlayerConnection> _logger;
        private readonly BlockingCollection<Action> _pendingNotices;
        private readonly Thread _senderThread;

        public PlayerConnection(AccessTokenOwner accessTokenOwner, IPlayerPresenceCallback callback, ILogger<PlayerConnection> logger)
        {
            AccessTokenOwner = accessTokenOwner ?? throw new ArgumentNullException(nameof(accessTokenOwner));
            PlayerPresenceState = PlayerPresenceState.Online;
            _callback = callback ?? throw new ArgumentNullException(nameof(callback));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _pendingNotices = new BlockingCollection<Action>();
            _senderThread = new Thread(SendPendingNotices);
            _senderThread.IsBackground = true;
            _senderThread.Start();
        }

        public AccessTokenOwner AccessTokenOwner { get; private set; }

        public PlayerPresenceState PlayerPresenceState { get; private set; }

        public void SendCurrentState(PlayerPresenceReport report)
        {
            AddNotice(() => _callback.OnCurrentStatusOfPlayersReported(report));
        }

        public void SendPlayerPresence(PlayerPresence presence)
        {
            AddNotice(() => _callback.OnPlayerPresenceChanged(presence));
        }

        public void SendPlayerProfileChange(int publicTag, string username)
        {
            AddNotice(() => _callback.OnPlayerProfileChanged(publicTag, username));
        }

        public void Stop()
        {
            _pendingNotices.CompleteAdding();
        }

        private void AddNotice(Action notice)
        {
            try
            {
                _pendingNotices.Add(notice);
            }
            catch (InvalidOperationException)
            {
                // Stop closes the queue when the player leaves, so a notice that arrives afterwards has nobody to reach.
            }
        }

        private void SendPendingNotices()
        {
            bool isReachable = true;
            foreach (Action notice in _pendingNotices.GetConsumingEnumerable())
            {
                if (isReachable)
                {
                    isReachable = TrySend(notice);
                }
            }
        }

        private bool TrySend(Action notice)
        {
            bool isSent = false;
            try
            {
                notice();
                isSent = true;
            }
            catch (CommunicationException ex)
            {
                _logger.LogWarning(ex, "A presence notice could not be delivered because the channel of the client failed.");
            }
            catch (TimeoutException ex)
            {
                _logger.LogWarning(ex, "A presence notice could not be delivered because the client took too long.");
            }
            catch (ObjectDisposedException ex)
            {
                _logger.LogWarning(ex, "A presence notice could not be delivered because the channel of the client was closed.");
            }

            return isSent;
        }
    }
}
