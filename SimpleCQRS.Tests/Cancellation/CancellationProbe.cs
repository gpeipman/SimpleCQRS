using System.Threading;

namespace SimpleCQRS.Tests.Cancellation
{
    internal sealed class CancellationProbe
    {
        public int PipelineCalls;
        public CancellationToken? PipelineToken;
        public int RequestCalls;
        public CancellationToken? RequestToken;
        public int NotificationCalls;
        public CancellationToken? NotificationToken;
        public int CancelNotificationCalls;
    }
}
