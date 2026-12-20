using System;
using System.Diagnostics;
using System.Threading;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>Polls the UI until a condition holds - never a fixed sleep.</summary>
    public static class UiWait
    {
        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(20);

        public static void Until(Func<bool> condition, string description, TimeSpan? timeout = null)
        {
            TimeSpan limit = timeout ?? DefaultTimeout;
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (true)
            {
                if (SafeEvaluate(condition))
                    return;

                if (stopwatch.Elapsed >= limit)
                    throw new TimeoutException("Timed out after " + limit.TotalSeconds + " s waiting for: " + description);

                Thread.Sleep(50);
            }
        }

        // UI Automation can throw while the tree is changing (element disappeared between calls);
        // treat that as "not yet" and try again.
        private static bool SafeEvaluate(Func<bool> condition)
        {
            try
            {
                return condition();
            }
            catch (Exception ex) when (!(ex is TimeoutException))
            {
                return false;
            }
        }
    }
}
