using System.Collections.Generic;
using HaoticniKupidon.Common.Contracts;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Server.State
{
    public class ClientEntry
    {
        public string SessionId { get; set; }

        public Person Person { get; set; }

        public IPersonCallback Callback { get; set; }

        public volatile bool AwaitingConfirm;

        public HashSet<string> BlockList { get; private set; }

        public readonly object BlockLock = new object();

        public ClientEntry()
        {
            BlockList = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            AwaitingConfirm = false;
        }
    }
}
