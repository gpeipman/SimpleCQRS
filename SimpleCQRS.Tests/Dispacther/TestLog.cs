using System.Collections.Generic;

namespace SimpleCQRS.Tests.Dispacther
{
    internal sealed class TestLog
    {
        public List<string> Entries { get; } = new List<string>();
    }
}
