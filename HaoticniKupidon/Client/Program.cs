using System;
using System.ServiceModel;
using System.Threading;
using HaoticniKupidon.Client.Callbacks;
using HaoticniKupidon.Client.Helpers;
using HaoticniKupidon.Common.Contracts;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Client
{
    class Program
    {
        private static IPersonService _proxy;
        private static readonly ManualResetEventSlim _inputReady = new ManualResetEventSlim(initialState: true);

        static void Main(string[] args)
        {
            Console.WriteLine("╔══════════════════════════════════════════════╗");
            Console.WriteLine("║       Haotični Kupidon  –  KLIJENT           ║");
            Console.WriteLine("╚══════════════════════════════════════════════╝");

            Action confirmAction = () =>
            {
                try   { _proxy?.ConfirmLetterRead(); }
                catch (Exception ex)
                { Console.WriteLine($"[!] Greška pri potvrdi: {ex.Message}"); }
            };

            var callback = new PersonCallback(confirmAction, _inputReady);
            var instanceContext = new InstanceContext(callback);

            var factory = new DuplexChannelFactory<IPersonService>(
                instanceContext,
                "WSDualHttpBinding_IPersonService");

            try
            {
                _proxy = factory.CreateChannel();

                Person person = InputValidator.ReadPersonFromConsole();

                bool registered = _proxy.InitSinglePerson(person);

                if (!registered)
                {
                    Console.WriteLine("[!] Username je već zauzet. Pokrenite aplikaciju ponovo.");
                    Console.ReadLine();
                    return;
                }

                Console.WriteLine($"\n[OK] Prijavljeni ste kao: {person.Username}");
                Console.WriteLine("Čekate pisma od Haotičnog Kupidona...\n");
                Console.WriteLine("Dostupne komande:");
                Console.WriteLine("  /block <username>  ->  blokira korisnika");
                Console.WriteLine("─────────────────────────────────────────\n");

                while (true)
                {
                    _inputReady.Wait();

                    string command = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(command))
                        continue;

                    if (command.StartsWith("/block ", StringComparison.OrdinalIgnoreCase))
                    {
                        string target = command.Substring(7).Trim();

                        if (string.IsNullOrEmpty(target))
                        {
                            Console.WriteLine("[!] Navedite username: /block <username>");
                        }
                        else
                        {
                            _proxy.BlockUser(target);
                            Console.WriteLine($"[OK] '{target}' je blokiran.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("[!] Nepoznata komanda. Koristite: /block <username>");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Greška] {ex.Message}");
                Console.ReadLine();
            }
            finally
            {
                try   { factory.Close(); }
                catch { factory.Abort(); }
            }
        }
    }
}
