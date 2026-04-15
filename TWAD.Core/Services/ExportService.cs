using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TWAD.Core.Models;

namespace TWAD.Core.Services
{
    public class ExportService
    {
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            WriteIndented = true
        };

        // Serialises accounts (with secrets already attached) to a string.
        public string Export(IEnumerable<AccountModel> accounts, bool asJson, bool encrypted)
        {
            string content;
            if (asJson)
            {
                var dtos = accounts.Select(ExportDto.FromModel).ToList();
                content = JsonSerializer.Serialize(dtos, JsonOpts);
            }
            else
            {
                var sb = new StringBuilder();
                foreach (var a in accounts)
                    sb.AppendLine(Parsing.OtpAuthUriParser.Generate(a));
                content = sb.ToString();
            }

            if (encrypted)
            {
                // TODO: AES encryption
                return "TWAD_ENC_" + Convert.ToBase64String(Encoding.UTF8.GetBytes(content));
            }

            return content;
        }

        /// Deserialises or parses a string back into AccountModels
        public IReadOnlyList<AccountModel> Import(string content)
        {
            if (content.StartsWith("TWAD_ENC_"))
            {
                var base64 = content.Substring("TWAD_ENC_".Length);
                content = Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            }

            if (content.TrimStart().StartsWith("["))
            {
                var dtos = JsonSerializer.Deserialize<List<ExportDto>>(content)
                    ?? throw new FormatException("Invalid export file");

                return dtos.Select(d => d.ToModel()).ToList();
            }
            else
            {
                var lines = content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
                var list = new List<AccountModel>();
                foreach (var line in lines)
                {
                    if (line.StartsWith("otpauth://"))
                        list.Add(Parsing.OtpAuthUriParser.Parse(line));
                }
                return list;
            }
        }


        private record ExportDto(
            string Issuer,
            string Label,
            string Secret,
            string Algorithm,
            int Digits,
            int Period)
        {
            public static ExportDto FromModel(AccountModel m) => new(
                m.Issuer,
                m.Label,
                m.Secret,
                m.Algorithm.ToString(),
                m.Digits,
                m.Period);

            public AccountModel ToModel() => new()
            {
                Issuer = Issuer,
                Label = Label,
                Secret = Secret,
                Algorithm = Enum.Parse<OtpAlgorithm>(Algorithm, ignoreCase: true),
                Digits = Digits,
                Period = Period
            };
        }
    }
}
