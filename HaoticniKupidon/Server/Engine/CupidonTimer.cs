using System;
using System.Collections.Generic;
using System.Threading;
using HaoticniKupidon.Common.Models;
using HaoticniKupidon.Server.State;

namespace HaoticniKupidon.Server.Engine
{
    public class CupidonTimer : IDisposable
    {
        private Timer _timer;

        private readonly object _roundLock = new object();

        private const int IntervalMs = 60_000;

        public CupidonTimer()
        {
            _timer = new Timer(SendLetters, null, IntervalMs, IntervalMs);
            Console.WriteLine("[Kupidon] Timer pokrenut. Pisma se šalju svakih 60 sekundi.");
        }

        private void SendLetters(object state)
        {
            lock (_roundLock)
            {
                IList<ClientEntry> allClients = RegistryStore.Instance.GetAllClients();

                if (allClients.Count < 2)
                {
                    Console.WriteLine("[Kupidon] Premalo prijavljenih osoba (potrebno >= 2).");
                    return;
                }

                Console.WriteLine($"\n[Kupidon] === Novi ciklus slanja pisama {DateTime.Now:HH:mm:ss} ===");

                foreach (var recipient in allClients)
                {

                    if (recipient.AwaitingConfirm)
                    {
                        Console.WriteLine($"[Kupidon] {recipient.Person.Username} se još uvek čeka da potvrdi – preskačem.");
                        continue;
                    }

                    ClientEntry bestSender   = null;
                    int         bestScore    = int.MinValue;

                    foreach (var candidate in allClients)
                    {
                        if (string.Equals(candidate.Person.Username,
                                          recipient.Person.Username,
                                          StringComparison.OrdinalIgnoreCase))
                            continue;

                        bool isBlocked;
                        lock (recipient.BlockLock)
                        {
                            isBlocked = recipient.BlockList.Contains(candidate.Person.Username);
                        }

                        if (isBlocked)
                        {
                            Console.WriteLine($"[Kupidon] {candidate.Person.Username} je blokiran od {recipient.Person.Username} – preskačem.");
                            continue;
                        }

                        int score = ScoringEngine.Calculate(candidate, recipient);

                        if (score > bestScore)
                        {
                            bestScore  = score;
                            bestSender = candidate;
                        }
                    }

                    if (bestSender == null)
                    {
                        Console.WriteLine($"[Kupidon] Nema dostupnog pošiljaoca za {recipient.Person.Username}.");
                        continue;
                    }

                    var (message, showPhone) = MessageGenerator.Generate();

                    var letter = new LoveLetter
                    {
                        Sender    = bestSender.Person,
                        Message   = message,
                        ShowPhone = showPhone
                    };

                    try
                    {
                        recipient.AwaitingConfirm = true;

                        recipient.Callback.ReceiveLetter(letter);

                        Console.WriteLine($"[Kupidon] Pismo: {bestSender.Person.Username} -> " +
                                          $"{recipient.Person.Username} | score: {bestScore} | " +
                                          $"poruka: \"{message}\"");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Kupidon] Greška pri slanju za {recipient.Person.Username}: {ex.Message}");
                        recipient.AwaitingConfirm = false;
                    }
                }

                Console.WriteLine($"[Kupidon] === Ciklus završen ===\n");
            }
        }

        public void TriggerNow()
        {
            Console.WriteLine("[Kupidon] Manuelni okidač primljen.");
            System.Threading.ThreadPool.QueueUserWorkItem(_ => SendLetters(null));
        }

        public void Dispose()
        {
            _timer?.Dispose();
            _timer = null;
        }
    }
}
