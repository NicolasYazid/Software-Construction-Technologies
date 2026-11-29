using System;

using GinRummy.Application.Ports.SocialCommunication;
using GinRummy.Domain;
using GinRummy.Domain.Entities.Authentication;
using GinRummy.Domain.Entities.Gameplay;
using GinRummy.Domain.Entities.PlayerCustomization;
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

        // A sanctioned player keeps reading and playing; the sanction only stops what it writes, in every chat.
        public ChatAccess SendMessage(int authorId, SendMessageRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            ChatAccess access = FindChatAccess(authorId);
            if (!access.IsRestricted && IsContentValid(request.Content))
            {
                DeliverMessage(authorId, request);
            }

            return access;
        }

        public ChatAccess FindChatAccess(int playerId)
        {
            ChatAccess access = ChatAccess.ForAllowed();
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                Ban restriction = _accessPolicy.FindChatRestriction(unitOfWork.ModerationRepository.GetBansOf(playerId));
                if (restriction != null)
                {
                    int localeId = unitOfWork.PlayerPreferencesRepository.FindById(playerId).LocaleId;
                    access = ChatAccess.ForRestricted(restriction.ReasonBan.GetNameFor(localeId), restriction.ExpiresAt);
                }
            }

            return access;
        }

        public void SendLobbyHistoryToPlayer(int playerId)
        {
            _chatMessageAnnouncer.SendLobbyHistoryToPlayer(playerId, _chatHistory.GetLobbyHistoryMessages());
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
            PlayerProfile authorProfile;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                authorProfile = FindAuthorProfile(unitOfWork, authorId);
            }

            SentChatMessage lobbyMessage = SentChatMessage.ForLobby(authorProfile, content);
            _chatHistory.AddMessage(lobbyMessage);
            _chatMessageAnnouncer.AnnounceMessageToAllPlayers(lobbyMessage);
        }

        private void SendMatchMessage(int authorId, string content)
        {
            PlayerProfile authorProfile;
            MatchSession matchSessionInProgress;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                authorProfile = FindAuthorProfile(unitOfWork, authorId);
                matchSessionInProgress = unitOfWork.MatchRepository.FindMatchSessionInProgressByPlayerAccountId(authorId);
            }

            if (matchSessionInProgress == null)
            {
                return;
            }

            int rivalId = FindRivalId(matchSessionInProgress, authorId);
            SentChatMessage matchMessage = SentChatMessage.ForMatch(authorProfile, content, matchSessionInProgress.MatchSessionId);
            _chatHistory.AddMessage(matchMessage);
            _chatMessageAnnouncer.SendMessageToAuthorAndAddressee(authorId, rivalId, matchMessage);
        }

        private void SendFriendMessage(int authorId, string content, int friendPublicTag)
        {
            PlayerProfile authorProfile;
            PlayerProfile friendProfile;
            bool hasFriendship = false;
            using (IUnitOfWork unitOfWork = _unitOfWorkFactory())
            {
                authorProfile = FindAuthorProfile(unitOfWork, authorId);
                friendProfile = unitOfWork.PlayerAccountRepository.FindByPublicTag(friendPublicTag);
                if (friendProfile != null)
                {
                    hasFriendship = unitOfWork.FriendshipRepository.FindFriendship(authorId, friendProfile.PlayerAccountId) != null
                        ? true
                        : false;
                }
            }

            bool canReceiveMessage = hasFriendship && _chatMessageAnnouncer.IsPlayerOnline(friendProfile.PlayerAccountId) ? true : false;
            if (!canReceiveMessage)
            {
                return;
            }

            SentChatMessage friendMessage = SentChatMessage.ForFriend(authorProfile, content, friendProfile);
            _chatHistory.AddMessage(friendMessage);
            _chatMessageAnnouncer.SendMessageToAuthorAndAddressee(authorId, friendProfile.PlayerAccountId, friendMessage);
        }

        private static bool IsContentValid(string content)
        {
            return !string.IsNullOrWhiteSpace(content) && (content.Length <= Message.ContentMaxLength) ? true : false;
        }

        private static PlayerProfile FindAuthorProfile(IUnitOfWork unitOfWork, int authorId)
        {
            PlayerProfile authorProfile = unitOfWork.PlayerAccountRepository.FindProfileByPlayerAccountId(authorId);
            if (authorProfile == null)
            {
                throw new InvalidAccessTokenException("The access token does not belong to a registered player.");
            }

            return authorProfile;
        }

        private static int FindRivalId(MatchSession matchSessionInProgress, int authorId)
        {
            int rivalId = NoRivalPlayerAccountId;
            foreach (MatchParticipant participant in matchSessionInProgress.Participants)
            {
                bool isRegisteredRival = participant.PlayerAccountId.HasValue && (participant.PlayerAccountId.Value != authorId)
                    ? true
                    : false;
                if (isRegisteredRival)
                {
                    rivalId = participant.PlayerAccountId.Value;
                }
            }

            return rivalId;
        }
    }
}
