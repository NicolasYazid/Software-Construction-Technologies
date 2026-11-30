namespace GinRummy.Domain.Entities.PlayerModeration
{
    public enum ReportMessageResult
    {
        Accepted,
        MessageNotFound,
        OwnMessage,
        MessageNotVisible,
        NoProhibitedWord,
        AlreadyReported,
        TooManyReportsPerMinute
    }
}
