namespace GinRummy.Application.Ports.PlayerModeration
{
    public interface IReportMessageUseCase
    {
        bool ReportMessage(string accessToken, int chatMessageId);
    }
}
