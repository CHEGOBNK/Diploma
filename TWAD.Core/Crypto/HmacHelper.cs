using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TWAD.Core.Models;

namespace TWAD.Core.Crypto
{
    public static class HmacHelper
    {
        public static byte[] Compute(OtpAlgorithm algorithm, byte[] key, byte[] data)
        {
            using HMAC hmac = algorithm switch
            {
                OtpAlgorithm.Sha256 => new HMACSHA256(key),
                OtpAlgorithm.Sha512 => new HMACSHA512(key),
                _ => new HMACSHA1(key)
            };

            return hmac.ComputeHash(data);
        }
    }
}
