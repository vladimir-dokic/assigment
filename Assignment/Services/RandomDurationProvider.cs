using System;

namespace Assignment.Services
{
    /// <summary>Random duration in the inclusive range 10..50 seconds.</summary>
    public class RandomDurationProvider : IDurationProvider
    {
        public const int MinSeconds = 10;
        public const int MaxSeconds = 50;

        private readonly Random _random;

        public RandomDurationProvider() : this(new Random())
        {
        }

        public RandomDurationProvider(Random random)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        // Random is not thread-safe; workers are created on the UI thread only.
        public int NextDuration() => _random.Next(MinSeconds, MaxSeconds + 1);
    }
}
