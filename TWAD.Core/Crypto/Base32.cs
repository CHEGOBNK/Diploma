using System;
using System.Collections.Generic;
using System.Text;

namespace TWAD.Core.Crypto
{
    public static class Base32
    {
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

        public static byte[] Decode(string input)
        {
            // Normalise: uppercase, strip padding and spaces
            input = input.ToUpperInvariant()
                         .Replace(" ", "")
                         .Replace("-", "")
                         .TrimEnd('=');

            if (input.Length == 0) return [];

            var output = new byte[input.Length * 5 / 8];
            int buffer = 0, bitsLeft = 0, index = 0;

            foreach (char c in input)
            {
                int value = Alphabet.IndexOf(c);
                if (value < 0)
                    throw new FormatException($"Invalid Base32 character: '{c}'");

                buffer = (buffer << 5) | value;
                bitsLeft += 5;

                if (bitsLeft >= 8)
                {
                    bitsLeft -= 8;
                    output[index++] = (byte)(buffer >> bitsLeft);
                }
            }

            return output;
        }

        public static string Encode(byte[] data)
        {
            var sb = new System.Text.StringBuilder();
            int buffer = 0, bitsLeft = 0;

            foreach (byte b in data)
            {
                buffer = (buffer << 8) | b;
                bitsLeft += 8;
                while (bitsLeft >= 5)
                {
                    bitsLeft -= 5;
                    sb.Append(Alphabet[(buffer >> bitsLeft) & 0x1F]);
                }
            }

            if (bitsLeft > 0)
                sb.Append(Alphabet[(buffer << (5 - bitsLeft)) & 0x1F]);

            return sb.ToString();
        }

        public static bool IsValid(string input)
        {
            try { Decode(input); return true; }
            catch { return false; }
        }
    }
}
