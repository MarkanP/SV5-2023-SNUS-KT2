using System;
using System.Security.Cryptography;

namespace HaoticniKupidon.Server.Engine
{
    public static class MessageGenerator
    {
        private static readonly string[] _messages =
        {
            "Radujem se našem susretu!",
            "Želim da se upoznamo.",
            "Nisam zainteresovan/a za upoznavanje."
        };

        private static readonly RNGCryptoServiceProvider _rng = new RNGCryptoServiceProvider();

        public static (string Message, bool ShowPhone) Generate()
        {
            byte[] buffer = new byte[4];
            _rng.GetBytes(buffer);
            uint raw = BitConverter.ToUInt32(buffer, 0);
            int index = (int)(raw % (uint)_messages.Length);

            string message = _messages[index];
            bool showPhone = (index != 2);

            return (message, showPhone);
        }
    }
}
