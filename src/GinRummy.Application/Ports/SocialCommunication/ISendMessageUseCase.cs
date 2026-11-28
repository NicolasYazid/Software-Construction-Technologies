using GinRummy.Application.UseCases.SocialCommunication;

namespace GinRummy.Application.Ports.SocialCommunication
{
    public interface ISendMessageUseCase
    {
        ChatAccess SendMessage(int authorId, SendMessageRequest request);

        ChatAccess FindChatAccess(int playerId);

        void SendLobbyHistoryToPlayer(int playerId);
    }
}
