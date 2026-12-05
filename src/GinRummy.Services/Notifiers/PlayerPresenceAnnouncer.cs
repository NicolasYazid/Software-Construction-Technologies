using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

using GinRummy.Application.Ports.PlayerPresence;
using GinRummy.Application.UseCases.PlayerPresence;
using GinRummy.Contracts.Services.PlayerPresence;
using GinRummy.Domain.Entities.Accounts.AccessTokens;
using GinRummy.Services.Mappers.PlayerPresence;
using Microsoft.Extensions.Logging;

namespace GinRummy.Services.Notifiers
{
    public class PlayerPresenceAnnouncer : IPlayerPresenceAnnouncer
    {
        private readonly ConcurrentDictionary<AccessTokenOwner, PlayerConnection> _playerConnections;
        private readonly ILogger<PlayerConnection> _connectionLogger;

        public PlayerPresenceAnnouncer(ILogger<PlayerConnection> connectionLogger)
        {
            _connectionLogger = connectionLogger ?? throw new ArgumentNullException(nameof(connectionLogger));
            _playerConnections = new ConcurrentDictionary<AccessTokenOwner, PlayerConnection>();
        }

        public void RegisterPlayerConnection(AccessTokenOwner accessTokenOwner, IPlayerPresenceCallback callback)
        {
            PlayerConnection newConnection = new PlayerConnection(accessTokenOwner, callback, _connectionLogger);
            PlayerConnection replacedConnection;
            _playerConnections.TryRemove(accessTokenOwner, out replacedConnection);
            _playerConnections[accessTokenOwner] = newConnection;

            if (replacedConnection != null)
            {
                replacedConnection.Stop();
            }
        }

        public void UnregisterPlayerConnection(AccessTokenOwner accessTokenOwner)
        {
            PlayerConnection removedConnection;
            _playerConnections.TryRemove(accessTokenOwner, out removedConnection);

            if (removedConnection != null)
            {
                removedConnection.Stop();
            }
        }

        public IList<OnlinePlayer> GetOnlinePlayers()
        {
            IList<OnlinePlayer> onlinePlayers = new List<OnlinePlayer>();

            foreach (PlayerConnection playerConnection in _playerConnections.Values)
            {
                onlinePlayers.Add(new OnlinePlayer(playerConnection.AccessTokenOwner, playerConnection.PlayerPresenceState));
            }

            return onlinePlayers;
        }

        public void SendCurrentPresenceStateOfPlayers(AccessTokenOwner playerToNotify, PlayersByState lists)
        {
            PlayerConnection playerConnection = FindPlayerConnection(playerToNotify);

            if (playerConnection == null)
            {
                return;
            }

            playerConnection.SendCurrentState(PlayerPresenceMapper.MapToPlayerPresenceReport(lists));
        }

        public void SendPlayerPresenceChange(AccessTokenOwner playerToNotify, PlayerPresenceChange change)
        {
            PlayerConnection playerConnection = FindPlayerConnection(playerToNotify);

            if (playerConnection == null)
            {
                return;
            }

            playerConnection.SendPlayerPresence(
                PlayerPresenceMapper.MapToPlayerPresence(change.Player, change.PlayerPresenceState, change.IsFriend));
        }

        // Any connected client may be showing the name or the picture of the player, so every one of them is told.
        public void AnnouncePlayerProfileChange(int publicTag, string username)
        {
            foreach (PlayerConnection playerConnection in _playerConnections.Values)
            {
                playerConnection.SendPlayerProfileChange(publicTag, username);
            }
        }

        private PlayerConnection FindPlayerConnection(AccessTokenOwner accessTokenOwner)
        {
            PlayerConnection foundConnection;
            _playerConnections.TryGetValue(accessTokenOwner, out foundConnection);

            return foundConnection;
        }
    }
}
