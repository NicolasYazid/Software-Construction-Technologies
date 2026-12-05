using System;
using System.ServiceModel;

using GinRummy.Application.Ports.Gameplay;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Contracts.DataContracts.Gameplay;
using GinRummy.Contracts.Faults.Shared;
using GinRummy.Contracts.Services.Gameplay;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Gameplay.Cards;
using GinRummy.Services.Mappers.Gameplay;
using GinRummy.Services.Notifiers;
using GinRummy.Services.Services.Shared;

namespace GinRummy.Services.Services.Gameplay
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession)]
    public class GameService : IGameService
    {
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly IPlayRoundUseCase _playRoundUseCase;
        private readonly OnlinePlayers<IGameCallback> _onlinePlayers;
        private int _subscribedPlayerId;
        private IGameCallback _subscribedCallback;

        public GameService(
            AccountAccessPolicy accessPolicy,
            IPlayRoundUseCase playRoundUseCase,
            OnlinePlayers<IGameCallback> onlinePlayers)
        {
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _playRoundUseCase = playRoundUseCase ?? throw new ArgumentNullException(nameof(playRoundUseCase));
            _onlinePlayers = onlinePlayers ?? throw new ArgumentNullException(nameof(onlinePlayers));
        }

        public void SubscribeToGame(string accessToken)
        {
            RunAsPlayer(accessToken, SubscribePlayer);
        }

        public bool RejoinGame(string accessToken)
        {
            return RunAsPlayer(accessToken, RejoinPlayer);
        }

        public bool TakeFirstCard(string accessToken)
        {
            return RunAsPlayer(accessToken, _playRoundUseCase.TakeFirstCard);
        }

        public bool PassFirstCard(string accessToken)
        {
            return RunAsPlayer(accessToken, _playRoundUseCase.PassFirstCard);
        }

        public bool DrawFromStock(string accessToken)
        {
            return RunAsPlayer(accessToken, _playRoundUseCase.DrawFromStock);
        }

        public bool DrawFromDiscardPile(string accessToken)
        {
            return RunAsPlayer(accessToken, _playRoundUseCase.DrawFromDiscardPile);
        }

        public bool Discard(string accessToken, PlayingCard card)
        {
            Card discardedCard = MatchMapper.MapToCard(card);

            return RunAsPlayer(accessToken, playerId => _playRoundUseCase.Discard(playerId, discardedCard));
        }

        public bool Knock(string accessToken, PlayingCard discardedCard)
        {
            Card knockCard = MatchMapper.MapToCard(discardedCard);

            return RunAsPlayer(accessToken, playerId => _playRoundUseCase.Knock(playerId, knockCard));
        }

        public void ForfeitRound(string accessToken)
        {
            RunAsPlayer(accessToken, _playRoundUseCase.ForfeitRound);
        }

        public void UnsubscribeFromGame()
        {
            LeaveGame();
        }

        private void RunAsPlayer(string accessToken, Action<int> action)
        {
            RunAsPlayer(accessToken, playerId =>
            {
                action(playerId);

                return true;
            });
        }

        private bool RunAsPlayer(string accessToken, Func<int, bool> move)
        {
            bool isAccepted;
            try
            {
                isAccepted = move(DuelPlayer.ToPlayerId(_accessPolicy.IdentifyByAccessToken(accessToken)));
            }
            catch (InvalidAccessTokenException)
            {
                throw ServiceFaultCommon.CreateServiceFault(ServiceFaultCode.SessionExpired);
            }

            return isAccepted;
        }

        private void SubscribePlayer(int playerId)
        {
            OperationContext context = OperationContext.Current;
            IGameCallback callback = context.GetCallbackChannel<IGameCallback>();
            _onlinePlayers.AddPlayer(playerId, callback);
            _subscribedPlayerId = playerId;
            _subscribedCallback = callback;
            context.Channel.Closed += HandleChannelClosed;
            context.Channel.Faulted += HandleChannelFaulted;
        }

        // A player who comes back after the match ended is not kept subscribed, because there is nothing left to show.
        private bool RejoinPlayer(int playerId)
        {
            SubscribePlayer(playerId);
            bool hasMatchToShow = _playRoundUseCase.Rejoin(playerId);
            if (!hasMatchToShow)
            {
                RemoveSubscription();
            }

            return hasMatchToShow;
        }

        private void LeaveGame()
        {
            if (RemoveSubscription())
            {
                _playRoundUseCase.ForfeitRound(_subscribedPlayerId);
            }
        }

        private void HandleLostConnection()
        {
            bool hasSubscription = RemoveSubscription();
            bool hasNewerSession = _onlinePlayers.FindDispatcherOfPlayer(_subscribedPlayerId) != null ? true : false;
            if (hasSubscription && !hasNewerSession)
            {
                _playRoundUseCase.WaitForReconnection(_subscribedPlayerId);
            }
        }

        private bool RemoveSubscription()
        {
            IGameCallback callbackToRemove = _subscribedCallback;
            bool hasSubscription = callbackToRemove != null ? true : false;
            if (hasSubscription)
            {
                _subscribedCallback = null;
                _onlinePlayers.RemovePlayer(_subscribedPlayerId, callbackToRemove);
            }

            return hasSubscription;
        }

        private void HandleChannelClosed(object sender, EventArgs e)
        {
            HandleLostConnection();
        }

        private void HandleChannelFaulted(object sender, EventArgs e)
        {
            HandleLostConnection();
        }
    }
}
