using System;
using System.Threading;
using System.ServiceModel;
using HaoticniKupidon.Common.Contracts;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Client.Callbacks
{
    [CallbackBehavior(UseSynchronizationContext = false,
                      ConcurrencyMode = ConcurrencyMode.Single)]
    public class PersonCallback : IPersonCallback
    {
        private readonly Action _onConfirm;
        private readonly ManualResetEventSlim _inputReady;

        public PersonCallback(Action onConfirm, ManualResetEventSlim inputReady)
        {
            _onConfirm  = onConfirm;
            _inputReady = inputReady;
        }

        public void ReceiveLetter(LoveLetter letter)
        {
            _inputReady.Reset();

            Console.WriteLine();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║                  NOVO PISMO!                     ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine($"║  Od:      {PadRight(letter.Sender.Username, 39)}║");
            Console.WriteLine($"║  Grad:    {PadRight(letter.Sender.City, 39)}║");
            Console.WriteLine($"║  Godine:  {PadRight(letter.Sender.Age.ToString(), 39)}║");

            if (letter.ShowPhone)
                Console.WriteLine($"║  Telefon: {PadRight(letter.Sender.PhoneNumber, 39)}║");

            Console.WriteLine($"║  Poruka:  {PadRight(letter.Message, 39)}║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.WriteLine(">>> Pritisnite ENTER da potvrdite prijem pisma...");

            Console.ReadLine();

            _onConfirm?.Invoke();

            _inputReady.Set();
        }

        private static string PadRight(string s, int width)
        {
            if (s == null) s = "";
            return s.Length > width ? s.Substring(0, width) : s.PadRight(width);
        }
    }
}
