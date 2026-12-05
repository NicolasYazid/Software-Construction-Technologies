namespace GinRummy.Domain.Entities.PlayerModeration.Reports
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
