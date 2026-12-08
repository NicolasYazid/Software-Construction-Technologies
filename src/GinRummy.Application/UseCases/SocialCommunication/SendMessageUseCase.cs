using System;

using GinRummy.Application.Ports.SocialCommunication;
using GinRummy.Application.UseCases.DirectDuel;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Accounts.PlayerAccounts;
using GinRummy.Domain.Entities.Gameplay;
using GinRummy.Domain.Entities.PlayerModeration;
using GinRummy.Domain.Entities.SocialCommunication;
using GinRummy.Domain.Shared;

namespace GinRummy.Application.UseCases.SocialCommunication
{
    public class SendMessageUseCase : ISendMessageUseCase
    {
        private const int NoRivalPlayerAccountId = 0;
        private readonly Func<IUnitOfWork> _unitOfWorkFactory;
        private readonly ChatHistory _chatHistory;
        private readonly IChatMessageAnnouncer _chatMessageAnnouncer;
        private readonly AccountAccessPolicy _accessPolicy;

        public SendMessageUseCase(
            Func<IUnitOfWork> unitOfWorkFactory,
            ChatHistory chatHistory,
            IChatMessageAnnouncer chatMessageAnnouncer,
            AccountAccessPolicy accessPolicy)
        {
            _unitOfWorkFactory = unitOfWorkFactory ?? throw new ArgumentNullException(nameof(unitOfWorkFactory));
            _chatHistory = chatHistory ?? throw new ArgumentNullException(nameof(chatHistory));
            _chatMessageAnnouncer = chatMessageAnnouncer ?? throw new ArgumentNullException(nameof(chatMessageAnnouncer));
            _accessPolicy = accessPolicy ?? throw new ArgumentNullException(nameof(accessPolicy));
        }

        public ChatAccess SendMessage(int authorId, SendMessageRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            ChatAccess access = ChatAccess.ForAllowed();
            Sanction sanction = FindActiveSanction(authorId);
            bool isChannelBlocked = (sanction != null) && ModerationRules.IsChannelBlocked(sanction, request.Channel) ? true : false;
            if (isChannelBlocked)
            {
                access = ChatAccess.ForRestricted(sanction);
            }
            else if (IsContentValid(request.Content))
            {
                DeliverMessage(authorId, request);
            }

            return access;
        }

        public ChatAccess FindChatAccess(int playerId)
        {
            ChatAccess access = ChatAccess.ForAllowed();
            Sanction sanction = FindActiveSanction(playerId);
            if (sanction != null)
            {
                access = ChatAccess.ForRestricted(sanction);
            }

            return access;
        }

        public void SendLobbyHistoryToPlayer(int playerId)
        {
            _chatMessageAnnouncer.SendLobbyHistoryToPlayer(playerId, _chatHistory.GetLobbyHistoryMessages());
        }

        private Sanction FindActiveSanction(int playerId)
        {
            Sanction sanction;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                sanction = _accessPolicy.FindChatRestriction(unitOfWork.ModerationRepository.GetSanctionsOf(playerId));
            }

            return sanction;
        }

        private void DeliverMessage(int authorId, SendMessageRequest request)
        {
            switch (request.Channel)
            {
                case MessageChannel.Lobby:
                    SendLobbyMessage(authorId, request.Content);
                    break;
                case MessageChannel.Match:
                    SendMatchMessage(authorId, request.Content);
                    break;
                case MessageChannel.Friend:
                    SendFriendMessage(authorId, request.Content, request.FriendPublicTag);
                    break;
                default:
                    break;
            }
        }

        private void SendLobbyMessage(int authorId, string content)
        {
            PlayerAccount authorPlayerAccount;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                authorPlayerAccount = FindAuthorPlayerAccount(unitOfWork, authorId);
            }

            SentChatMessage lobbyMessage = SentChatMessage.ForLobby(authorPlayerAccount, content);
            _chatHistory.AddMessage(lobbyMessage);
            _chatMessageAnnouncer.AnnounceMessageToAllPlayers(lobbyMessage);
        }

        private void SendMatchMessage(int authorId, string content)
        {
            PlayerAccount authorPlayerAccount;
            MatchSession matchSessionInProgress;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                authorPlayerAccount = FindAuthorPlayerAccount(unitOfWork, authorId);
                matchSessionInProgress = unitOfWork.MatchRepository.FindMatchSessionInProgressByPlayerAccountId(authorId);
            }

            if (matchSessionInProgress == null)
            {
                return;
            }

            int rivalId = FindRivalId(matchSessionInProgress, authorId);
            SentChatMessage matchMessage = SentChatMessage.ForMatch(authorPlayerAccount, content, matchSessionInProgress.MatchSessionId);
            _chatHistory.AddMessage(matchMessage);
            _chatMessageAnnouncer.SendMessageToAuthorAndAddressee(authorId, rivalId, matchMessage);
        }

        private void SendFriendMessage(int authorId, string content, int friendPublicTag)
        {
            PlayerAccount authorPlayerAccount;
            PlayerAccount friendPlayerAccount;
            bool hasFriendship = false;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                authorPlayerAccount = FindAuthorPlayerAccount(unitOfWork, authorId);
                friendPlayerAccount = unitOfWork.PlayerAccountRepository.FindByPublicTag(friendPublicTag);
                if (friendPlayerAccount != null)
                {
                    hasFriendship = unitOfWork.FriendshipRepository.FindFriendship(authorId, friendPlayerAccount.PlayerAccountId) != null
                        ? true
                        : false;
                }
            }

            bool canReceiveMessage = hasFriendship && _chatMessageAnnouncer.IsPlayerOnline(friendPlayerAccount.PlayerAccountId)
                ? true
                : false;
            if (!canReceiveMessage)
            {
                return;
            }

            SentChatMessage friendMessage = SentChatMessage.ForFriend(authorPlayerAccount, content, friendPlayerAccount);
            _chatHistory.AddMessage(friendMessage);
            _chatMessageAnnouncer.SendMessageToAuthorAndAddressee(authorId, friendPlayerAccount.PlayerAccountId, friendMessage);
        }

        private static bool IsContentValid(string content)
        {
            return !string.IsNullOrWhiteSpace(content) && (content.Length <= ChatMessageRules.ContentMaxLength) ? true : false;
        }

        private static PlayerAccount FindAuthorPlayerAccount(IUnitOfWork unitOfWork, int authorId)
        {
            PlayerAccount authorPlayerAccount = unitOfWork.PlayerAccountRepository.FindByPlayerAccountId(authorId);
            if (authorPlayerAccount == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return authorPlayerAccount;
        }

        // A rival guest reads the match chat under the negative of its session, the same identifier it plays with.
        private static int FindRivalId(MatchSession matchSessionInProgress, int authorId)
        {
            int rivalId = NoRivalPlayerAccountId;
            foreach (MatchParticipant participant in matchSessionInProgress.Participants)
            {
                int participantId = DuelPlayer.ToPlayerId(participant.PlayerAccountId, participant.GuestSessionId);
                if (participantId != authorId)
                {
                    rivalId = participantId;
                }
            }

            return rivalId;
        }
    }
}
