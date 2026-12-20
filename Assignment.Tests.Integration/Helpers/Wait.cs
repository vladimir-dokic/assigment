using System;
using System.Diagnostics;
using System.Threading;

namespace Assignment.Tests.Integration.Helpers
{
    /// <summary>Polls a condition instead of sleeping for a fixed time.</summary>
    public static class Wait
    {
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(15);

        public static void Until(Func<bool> condition, string description, TimeSpan? timeout = null)
        {
            if (!TryUntil(condition, timeout ?? DefaultTimeout))
                throw new TimeoutException("Timed out waiting for: " + description);
        }

        public static bool TryUntil(Func<bool> condition, TimeSpan timeout)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            while (true)
            {
                if (condition())
                    return true;

                if (stopwatch.Elapsed >= timeout)
                    return false;

                Thread.Sleep(10);
            }
        }
    }
}
