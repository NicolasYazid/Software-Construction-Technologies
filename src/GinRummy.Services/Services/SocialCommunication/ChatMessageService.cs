using System;
using System.ServiceModel;

using GinRummy.Application.Ports.SocialCommunication;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Application.UseCases.SocialCommunication;
using GinRummy.Contracts.DataContracts.SocialCommunication;
using GinRummy.Contracts.Services.SocialCommunication;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Services.Mappers.SocialCommunication;
using GinRummy.Services.Notifiers;

namespace GinRummy.Services.Services.SocialCommunication
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession)]
    public class ChatMessageService : IChatMessageService
    {
        private readonly AccountAccessPolicy _accessPolicy;
        private readonly ISendMessageUseCase _sendMessageUseCase;
        private readonly OnlinePlayers<IChatMessageCallback> _onlinePlayers;
        private int _subscribedPlayerId;
        private IChatMessageCallback _subscribedCallback;

        public ChatMessageService(
            AccountAccessPolicy accessPolicy,
            ISendMessageUseCase sendMessageUseCase,
            OnlinePlayers<IChatMessageCallback> onlinePlayers)
        {
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
            _sendMessageUseCase = sendMessageUseCase ?? throw new ArgumentNullException(nameof(sendMessageUseCase));
            _onlinePlayers = onlinePlayers ?? throw new ArgumentNullException(nameof(onlinePlayers));
        }

        // A sanctioned player and a guest still subscribe, because both read the chats while they cannot write in them.
        public ChatAccessOutcome SubscribeToChat(string accessToken)
        {
            int playerId = DuelPlayer.ToPlayerId(_accessPolicy.IdentifyByAccessToken(accessToken));
            OperationContext context = OperationContext.Current;
            IChatMessageCallback callback = context.GetCallbackChannel<IChatMessageCallback>();
            _onlinePlayers.AddPlayer(playerId, callback);
            _subscribedPlayerId = playerId;
            _subscribedCallback = callback;
            context.Channel.Closed += HandleChannelClosed;
            context.Channel.Faulted += HandleChannelFaulted;
            _sendMessageUseCase.SendLobbyHistoryToPlayer(playerId);

            return ChatMessageMapper.MapToChatAccessOutcome(_sendMessageUseCase.FindChatAccess(playerId));
        }

        public ChatAccessOutcome SendMessage(string accessToken, MessageToSend message)
        {
            int authorId = _accessPolicy.IdentifyPlayerByAccessToken(accessToken);
            ChatAccess access = _sendMessageUseCase.SendMessage(authorId, ChatMessageMapper.MapToSendMessageRequest(message));

            return ChatMessageMapper.MapToChatAccessOutcome(access);
        }

        public void UnsubscribeFromChat()
        {
            LeaveChat();
        }

        private void LeaveChat()
        {
            IChatMessageCallback callbackToRemove = _subscribedCallback;
            if (callbackToRemove == null)
            {
                return;
            }

            _subscribedCallback = null;
            _onlinePlayers.RemovePlayer(_subscribedPlayerId, callbackToRemove);
        }

        private void HandleChannelClosed(object sender, EventArgs e)
        {
            LeaveChat();
        }

        private void HandleChannelFaulted(object sender, EventArgs e)
        {
            LeaveChat();
        }
    }
}
