using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Models;

namespace TWAD.Core.Crypto
{
    public static class TotpGenerator
    {
        public static string Generate(AccountModel account, DateTimeOffset? atTime = null)
        {
            DateTimeOffset time = atTime ?? DateTimeOffset.UtcNow;

            byte[] key = Base32.Decode(account.Secret);
            long step = TimeStepCalculator.GetStep(time, account.Period);

            // Counter as big-endian 8-byte array (RFC 4226)
            byte[] counter = BitConverter.GetBytes(step);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(counter);

            byte[] hash = HmacHelper.Compute(account.Algorithm, key, counter);

            // Dynamic truncation
            int offset = hash[^1] & 0x0F;
            int binary =
                ((hash[offset] & 0x7F) << 24) |
                ((hash[offset + 1] & 0xFF) << 16) |
                ((hash[offset + 2] & 0xFF) << 8) |
                 (hash[offset + 3] & 0xFF);

            int otp = binary % (int)Math.Pow(10, account.Digits);
            return otp.ToString().PadLeft(account.Digits, '0');
        }
    }
}
