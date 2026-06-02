using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace HaoticniKupidon.Server.State
{
    public sealed class RegistryStore
    {
        private static readonly RegistryStore _instance = new RegistryStore();

        private readonly ConcurrentDictionary<string, ClientEntry> _clients;

        private RegistryStore()
        {
            _clients = new ConcurrentDictionary<string, ClientEntry>(
                StringComparer.OrdinalIgnoreCase);
        }

        public static RegistryStore Instance => _instance;

        public bool TryRegister(string username, ClientEntry entry)
        {
            return _clients.TryAdd(username, entry);
        }

        public IList<ClientEntry> GetAllClients()
        {
            return new List<ClientEntry>(_clients.Values);
        }

        public ClientEntry GetClientBySessionId(string sessionId)
        {
            foreach (var entry in _clients.Values)
            {
                if (entry.SessionId == sessionId)
                    return entry;
            }
            return null;
        }

        public bool IsRegistered(string username)
        {
            return _clients.ContainsKey(username);
        }
    }
}
