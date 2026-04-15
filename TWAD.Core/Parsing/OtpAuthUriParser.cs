using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Models;

namespace TWAD.Core.Parsing
{
    public static class OtpAuthUriParser
    {
        /// Throws FormatException if the URI is not a valid TOTP URI.
        public static AccountModel Parse(string uri)
        {
            if (!uri.StartsWith("otpauth://totp/", StringComparison.OrdinalIgnoreCase))
                throw new FormatException("URI must start with otpauth://totp/");

            var u = new Uri(uri);
            var query = System.Web.HttpUtility.ParseQueryString(u.Query);

            string secret = query["secret"]
                ?? throw new FormatException("Missing 'secret' parameter");

            // Label is the path after the type — may be "Issuer:account" or just "account"
            string rawLabel = Uri.UnescapeDataString(u.AbsolutePath.TrimStart('/'));
            string issuer = query["issuer"] ?? string.Empty;
            string label = rawLabel;

            if (rawLabel.Contains(':'))
            {
                var parts = rawLabel.Split(':', 2);
                if (string.IsNullOrEmpty(issuer)) issuer = parts[0];
                label = parts[1];
            }

            var algorithm = (query["algorithm"] ?? "SHA1").ToUpperInvariant() switch
            {
                "SHA256" => OtpAlgorithm.Sha256,
                "SHA512" => OtpAlgorithm.Sha512,
                _ => OtpAlgorithm.Sha1
            };

            int digits = int.TryParse(query["digits"], out int d) ? d : 6;
            int period = int.TryParse(query["period"], out int p) ? p : 30;

            if (!SecretValidator.IsValid(secret))
                throw new FormatException("Secret is not valid Base32");

            return new AccountModel
            {
                Issuer = issuer.Trim(),
                Label = label.Trim(),
                Secret = SecretValidator.Normalise(secret),
                Algorithm = algorithm,
                Digits = digits,
                Period = period
            };
        }

        public static string Generate(AccountModel account)
        {
            var issuer = Uri.EscapeDataString(account.Issuer);
            var label = Uri.EscapeDataString(account.Label);
            var secret = account.Secret;
            var algo = account.Algorithm.ToString().ToUpperInvariant();
            
            var uri = $"otpauth://totp/{issuer}:{label}?secret={secret}&issuer={issuer}&algorithm={algo}&digits={account.Digits}&period={account.Period}";
            return uri;
        }
    }
}
