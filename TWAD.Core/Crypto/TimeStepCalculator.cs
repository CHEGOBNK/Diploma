using System;
using System.Collections.Generic;
using System.Text;

namespace TWAD.Core.Crypto
{
    public static class TimeStepCalculator
    {
        private static readonly DateTimeOffset Epoch =
            new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public static long GetStep(DateTimeOffset time, int period) =>
            (long)(time - Epoch).TotalSeconds / period;

        public static int SecondsRemaining(DateTimeOffset time, int period)
        {
            long totalSeconds = (long)(time - Epoch).TotalSeconds;
            return period - (int)(totalSeconds % period);
        }

        public static double FractionRemaining(DateTimeOffset time, int period)
        {
            long totalSeconds = (long)(time - Epoch).TotalSeconds;
            int elapsed = (int)(totalSeconds % period);
            return (double)(period - elapsed) / period;
        }
    }
}
