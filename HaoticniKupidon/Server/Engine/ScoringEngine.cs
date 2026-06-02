using System;
using System.Security.Cryptography;
using HaoticniKupidon.Server.State;

namespace HaoticniKupidon.Server.Engine
{
    public static class ScoringEngine
    {

        private static readonly RNGCryptoServiceProvider _rng = new RNGCryptoServiceProvider();

        public static int Calculate(ClientEntry sender, ClientEntry recipient)
        {
            int score = 0;

            if (string.Equals(sender.Person.City, recipient.Person.City,
                StringComparison.OrdinalIgnoreCase))
            {
                score += 30;
            }

            if (Math.Abs(sender.Person.Age - recipient.Person.Age) <= 2)
            {
                score += 20;
            }

            byte[] buffer = new byte[4];
            _rng.GetBytes(buffer);
            uint rawValue = BitConverter.ToUInt32(buffer, 0);
            score += (int)(rawValue % 101);

            return score;
        }
    }
}
