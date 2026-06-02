using System;
using System.ServiceModel;
using HaoticniKupidon.Common.Contracts;
using HaoticniKupidon.Common.Models;
using HaoticniKupidon.Server.State;

namespace HaoticniKupidon.Server.Services
{
    [ServiceBehavior(
        InstanceContextMode = InstanceContextMode.Single,
        ConcurrencyMode     = ConcurrencyMode.Multiple)]
    public class PersonService : IPersonService
    {
        public bool InitSinglePerson(Person person)
        {
            string sessionId = OperationContext.Current.SessionId;

            IPersonCallback callback = OperationContext.Current
                .GetCallbackChannel<IPersonCallback>();

            var entry = new ClientEntry
            {
                SessionId = sessionId,
                Person    = person,
                Callback  = callback
            };

            bool registered = RegistryStore.Instance.TryRegister(person.Username, entry);

            if (registered)
                Console.WriteLine($"[Servis] Registrovan: {person.Username} | {person.City} | {person.Age} god.");
            else
                Console.WriteLine($"[Servis] Username '{person.Username}' je već zauzet.");

            return registered;
        }

        public void ConfirmLetterRead()
        {
            string sessionId = OperationContext.Current.SessionId;

            ClientEntry client = RegistryStore.Instance.GetClientBySessionId(sessionId);
            if (client != null)
            {
                client.AwaitingConfirm = false;
                Console.WriteLine($"[Servis] {client.Person.Username} potvrdio/la prijem pisma.");
            }
        }

        public void BlockUser(string username)
        {
            string sessionId = OperationContext.Current.SessionId;

            ClientEntry client = RegistryStore.Instance.GetClientBySessionId(sessionId);
            if (client == null) return;

            lock (client.BlockLock)
            {
                client.BlockList.Add(username);
            }

            Console.WriteLine($"[Servis] {client.Person.Username} blokirao/la: {username}");
        }
    }
}
