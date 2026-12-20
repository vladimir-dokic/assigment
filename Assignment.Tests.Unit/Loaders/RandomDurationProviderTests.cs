using Assignment.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Assignment.Tests.Loaders
{
    [TestClass]
    [TestCategory("Unit")]
    public class RandomDurationProviderTests
    {
        [TestMethod]
        public void NextDuration_AlwaysWithin10And50Seconds()
        {
            // Seeded, so the test is deterministic.
            var provider = new RandomDurationProvider(new Random(12345));
            int min = int.MaxValue, max = int.MinValue;

            for (int i = 0; i < 10000; i++)
            {
                int value = provider.NextDuration();
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }

            Assert.IsTrue(min >= 10, "min was " + min);
            Assert.IsTrue(max <= 50, "max was " + max);
        }

        [TestMethod]
        public void NextDuration_BoundsAreInclusive()
        {
            // Random.Next(min, max) excludes max, so the upper argument has to be 51.
            var random = new RecordingRandom();
            var provider = new RandomDurationProvider(random);

            provider.NextDuration();

            Assert.AreEqual(10, random.RequestedMin);
            Assert.AreEqual(51, random.RequestedMaxExclusive);
        }

        [DataTestMethod]
        [DataRow(10)]
        [DataRow(50)]
        public void NextDuration_ReturnsValuesAtTheBoundaries(int boundary)
        {
            var provider = new RandomDurationProvider(new FixedRandom(boundary));

            Assert.AreEqual(boundary, provider.NextDuration());
        }

        private class RecordingRandom : Random
        {
            public int RequestedMin { get; private set; }
            public int RequestedMaxExclusive { get; private set; }

            public override int Next(int minValue, int maxValue)
            {
                RequestedMin = minValue;
                RequestedMaxExclusive = maxValue;
                return minValue;
            }
        }

        private class FixedRandom : Random
        {
            private readonly int _value;
            public FixedRandom(int value) { _value = value; }
            public override int Next(int minValue, int maxValue) => _value;
        }
    }
}
