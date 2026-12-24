namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class PingRequest : IRequest<string>
    {
        public string Value;
        public bool Fail;
        public bool PublishEvents;
        public string Payload;
    }
}
