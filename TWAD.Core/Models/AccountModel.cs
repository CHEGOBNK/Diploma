using System;
using System.Collections.Generic;
using System.Text;

namespace TWAD.Core.Models
{
    public enum OtpAlgorithm { Sha1, Sha256, Sha512 }

    public record AccountModel
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Issuer { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Secret { get; set; } = string.Empty;   // Base32, never stored raw
        public OtpAlgorithm Algorithm { get; set; } = OtpAlgorithm.Sha1;
        public int Digits { get; set; } = 6;
        public int Period { get; set; } = 30;
        public int SortOrder { get; set; } = 0;
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

        public string DisplayName =>
            (Issuer, Label) switch
            {
                ({ Length: > 0 }, { Length: > 0 }) => $"{Issuer} ({Label})",
                ({ Length: > 0 }, _) => Issuer,
                (_, { Length: > 0 }) => Label,
                _ => "Unknown account"
    };
    }
}
