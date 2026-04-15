using System.Buffers.Text;
using TWAD.Core;
using TWAD.Core.Models;
using TWAD.Core.Crypto;

namespace TWAD.Core.Tests
{
    public class TotpGeneratorTests
    {
        // RFC 6238 uses the ASCII string "12345678901234567890" as the secret
        // encoded in each algorithm's key size
        private static readonly string Sha1Secret = Base32.Encode(
            System.Text.Encoding.ASCII.GetBytes("12345678901234567890"));
        private static readonly string Sha256Secret = Base32.Encode(
            System.Text.Encoding.ASCII.GetBytes("12345678901234567890123456789012"));
        private static readonly string Sha512Secret = Base32.Encode(
            System.Text.Encoding.ASCII.GetBytes(
                "1234567890123456789012345678901234567890123456789012345678901234"));

        // RFC 6238 Table 1 test vectors
        [Theory]
        [InlineData(59L, "94287082", OtpAlgorithm.Sha1)]
        [InlineData(59L, "46119246", OtpAlgorithm.Sha256)]
        [InlineData(59L, "90693936", OtpAlgorithm.Sha512)]
        [InlineData(1111111109L, "07081804", OtpAlgorithm.Sha1)]
        [InlineData(1111111109L, "68084774", OtpAlgorithm.Sha256)]
        [InlineData(1111111109L, "25091201", OtpAlgorithm.Sha512)]
        [InlineData(1111111111L, "14050471", OtpAlgorithm.Sha1)]
        [InlineData(2000000000L, "69279037", OtpAlgorithm.Sha1)]
        [InlineData(20000000000L, "65353130", OtpAlgorithm.Sha1)]
        public void Generate_MatchesRfc6238Vectors(long unixSeconds, string expected, OtpAlgorithm algo)
        {
            var secret = algo switch
            {
                OtpAlgorithm.Sha256 => Sha256Secret,
                OtpAlgorithm.Sha512 => Sha512Secret,
                _ => Sha1Secret
            };

            var account = new AccountModel
            {
                Secret = secret,
                Algorithm = algo,
                Digits = 8,
                Period = 30
            };

            var time = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
            var result = TotpGenerator.Generate(account, time);

            Assert.Equal(expected, result);
        }
    }
}
