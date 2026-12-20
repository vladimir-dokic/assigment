using System.Collections.Generic;
using System.Linq;
using Assignment.Services;

namespace Assignment.Tests.Helpers
{
    /// <summary>Returns the given durations in order (the last one repeats).</summary>
    public class FixedDurationProvider : IDurationProvider
    {
        private readonly Queue<int> _durations;
        private int _last;

        public FixedDurationProvider(params int[] durations)
        {
            _durations = new Queue<int>(durations);
            _last = durations.LastOrDefault();
        }

        public int NextDuration()
        {
            if (_durations.Count > 0)
                _last = _durations.Dequeue();

            return _last;
        }
    }
}
