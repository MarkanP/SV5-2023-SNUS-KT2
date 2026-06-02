using System;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Client.Helpers
{
    public static class InputValidator
    {
        public static Person ReadPersonFromConsole()
        {
            Console.WriteLine("\n──── Unesite vaše podatke ────");

            var person = new Person();

            person.Username     = ReadNonEmpty("Username     : ");
            person.City         = ReadNonEmptyNoDigits("Grad         : ");
            person.Age          = ReadPositiveInt("Godine       : ");
            person.PhoneNumber  = ReadNonEmpty("Broj telefona: ");

            return person;
        }

        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("[!] Polje ne sme biti prazno. Pokušajte ponovo.");
                    continue;
                }

                return input;
            }
        }

        private static string ReadNonEmptyNoDigits(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("[!] Polje ne sme biti prazno. Pokušajte ponovo.");
                    continue;
                }

                bool onlyDigits = true;
                foreach (char c in input)
                {
                    if (!char.IsDigit(c)) { onlyDigits = false; break; }
                }

                if (onlyDigits)
                {
                    Console.WriteLine("[!] Naziv ne sme biti broj. Pokušajte ponovo.");
                    continue;
                }

                return input;
            }
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("[!] Polje ne sme biti prazno. Pokušajte ponovo.");
                    continue;
                }

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("[!] Morate uneti broj (npr. 25). Pokušajte ponovo.");
                    continue;
                }

                if (value <= 0)
                {
                    Console.WriteLine("[!] Broj mora biti pozitivan (> 0). Pokušajte ponovo.");
                    continue;
                }

                return value;
            }
        }
    }
}
