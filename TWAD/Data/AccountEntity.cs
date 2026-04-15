using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Models;

namespace TWAD.Data
{
    [Table("accounts")]
    public class AccountEntity
    {
        [PrimaryKey]
        public string Id { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Algorithm { get; set; } = "Sha1";
        public int Digits { get; set; } = 6;
        public int Period { get; set; } = 30;
        public int SortOrder { get; set; } = 0;
        public long CreatedAtTicks { get; set; }

        public AccountModel ToModel() => new()
        {
            Id = Guid.Parse(Id),
            Issuer = Issuer,
            Label = Label,
            Algorithm = Enum.Parse<OtpAlgorithm>(Algorithm),
            Digits = Digits,
            Period = Period,
            SortOrder = SortOrder,
            CreatedAt = new DateTimeOffset(CreatedAtTicks, TimeSpan.Zero)
        };

        public static AccountEntity FromModel(AccountModel m) => new()
        {
            Id = m.Id.ToString(),
            Issuer = m.Issuer,
            Label = m.Label,
            Algorithm = m.Algorithm.ToString(),
            Digits = m.Digits,
            Period = m.Period,
            SortOrder = m.SortOrder,
            CreatedAtTicks = m.CreatedAt.UtcTicks
        };
    }
}
