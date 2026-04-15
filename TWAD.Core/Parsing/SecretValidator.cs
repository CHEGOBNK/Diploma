using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Crypto;

namespace TWAD.Core.Parsing
{
    public static class SecretValidator
    {
        public static bool IsValid(string? secret)
        {
            if (string.IsNullOrWhiteSpace(secret)) return false;
            return Base32.IsValid(secret);
        }

        public static string Normalise(string secret) =>
            secret.ToUpperInvariant()
                  .Replace(" ", "")
                  .Replace("-", "");
    }
}
