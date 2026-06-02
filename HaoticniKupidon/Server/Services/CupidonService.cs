using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using HaoticniKupidon.Common.Contracts;
using HaoticniKupidon.Common.Models;
using HaoticniKupidon.Server.Engine;
using HaoticniKupidon.Server.State;

namespace HaoticniKupidon.Server.Services
{
    [ServiceBehavior(
        InstanceContextMode = InstanceContextMode.Single,
        ConcurrencyMode     = ConcurrencyMode.Multiple)]
    public class CupidonService : ICupidonService
    {
        private readonly CupidonTimer _timer;

        public CupidonService(CupidonTimer timer)
        {
            _timer = timer ?? throw new ArgumentNullException(nameof(timer));
        }

        public List<Person> GetRegisteredPersons()
        {
            var clients = RegistryStore.Instance.GetAllClients();

            Console.WriteLine($"[CupidonService] GetRegisteredPersons -> {clients.Count} osoba.");

            return clients.Select(c => c.Person).ToList();
        }

        public void TriggerRound()
        {
            Console.WriteLine($"[CupidonService] Manuelni okidač u {DateTime.Now:HH:mm:ss}");
            _timer.TriggerNow();
        }
    }
}
