using Assignment.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Assignment.Tests.Loaders
{
    // Tests the logic of a single thread (ThreadWorker): progress, cancel and tick.
    // No real threads or timers - Duration and Elapsed are set directly.

    [TestClass]
    [TestCategory("Unit")]
    public class ThreadWorkerTests
    {
        [TestMethod]
        public void Progress_WhenElapsedIsHalfOfDuration_Returns50()
        {
            // Arrange
            var worker = new ThreadWorker { Duration = 50, Elapsed = 25 };

            // Act
            double result = worker.Progress;

            // Assert
            Assert.AreEqual(50.0, result);
        }

        [TestMethod]
        public void Progress_WhenCompleted_Returns100()
        {
            // Arrange
            var worker = new ThreadWorker { Duration = 30, Elapsed = 30 };

            // Act
            double result = worker.Progress;

            // Assert
            Assert.AreEqual(100.0, result);
        }

        [TestMethod]
        public void Cancel_WhenCalled_SetsIsActiveToFalse()
        {
            // Arrange
            var worker = new ThreadWorker(20);

            // Act
            worker.Cancel();

            // Assert
            Assert.IsFalse(worker.IsActive);
        }

        // ---- additional tests ----

        [DataTestMethod]
        [DataRow(50, 0, 0.0, DisplayName = "not started")]
        [DataRow(50, 10, 20.0, DisplayName = "20 percent")]
        [DataRow(3, 1, 33.333333333, DisplayName = "no integer division")]
        [DataRow(10, 10, 100.0, DisplayName = "exactly done")]
        [DataRow(10, 15, 100.0, DisplayName = "elapsed past duration is capped at 100")]
        [DataRow(10, -3, 0.0, DisplayName = "negative elapsed is floored at 0")]
        [DataRow(0, 5, 0.0, DisplayName = "zero duration gives 0, not a division error")]
        public void Progress_ForGivenDurationAndElapsed_IsClampedPercentage(int duration, int elapsed, double expected)
        {
            var worker = new ThreadWorker { Duration = duration, Elapsed = elapsed };

            Assert.AreEqual(expected, worker.Progress, 1e-6);
        }

        [TestMethod]
        public void Constructor_WithNonPositiveDuration_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new ThreadWorker(0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new ThreadWorker(-1));
        }

        [TestMethod]
        public void NewWorker_IsActiveAndRunning()
        {
            var worker = new ThreadWorker(10);

            Assert.IsTrue(worker.IsActive);
            Assert.IsTrue(worker.CanCancel);
            Assert.AreEqual(ThreadStatus.Running, worker.Status);
            Assert.AreEqual(0.0, worker.Progress);
        }

        [TestMethod]
        public void Cancel_CalledTwice_StaysCancelled()
        {
            var worker = new ThreadWorker(10);

            worker.Cancel();
            worker.Cancel();

            Assert.IsFalse(worker.IsActive);
            Assert.AreEqual(ThreadStatus.Cancelled, worker.Status);
            Assert.IsTrue(worker.CancellationToken.IsCancellationRequested);
        }

        [TestMethod]
        public void Tick_WhenActive_AdvancesElapsedByOneSecond()
        {
            var worker = new ThreadWorker(10);

            worker.Tick();
            worker.Tick();

            Assert.AreEqual(2, worker.Elapsed);
            Assert.AreEqual(20.0, worker.Progress);
        }

        [TestMethod]
        public void Tick_WhenCancelled_DoesNotAdvance()
        {
            var worker = new ThreadWorker(10) { Elapsed = 4 };
            worker.Cancel();

            worker.Tick();

            Assert.AreEqual(4, worker.Elapsed);
            Assert.AreEqual(40.0, worker.Progress);
        }

        [TestMethod]
        public void Tick_WhenCompleted_DoesNotGoPastDuration()
        {
            var worker = new ThreadWorker(2);

            worker.Tick();
            worker.Tick();
            worker.Tick();

            Assert.AreEqual(2, worker.Elapsed);
            Assert.AreEqual(ThreadStatus.Completed, worker.Status);
            Assert.IsFalse(worker.CanCancel);
            Assert.IsTrue(worker.IsActive, "A completed worker was not cancelled.");
        }

        [TestMethod]
        public void Tick_RaisesPropertyChangedForProgress()
        {
            var worker = new ThreadWorker(10);
            var changed = new List<string>();
            worker.PropertyChanged += (s, e) => changed.Add(e.PropertyName);

            worker.Tick();

            CollectionAssert.Contains(changed, nameof(ThreadWorker.Progress));
        }

        [TestMethod]
        public void Cancel_RaisesPropertyChangedForIsActiveAndStatus()
        {
            var worker = new ThreadWorker(10);
            var changed = new List<string>();
            worker.PropertyChanged += (s, e) => changed.Add(e.PropertyName);

            worker.Cancel();

            CollectionAssert.Contains(changed, nameof(ThreadWorker.IsActive));
            CollectionAssert.Contains(changed, nameof(ThreadWorker.Status));
        }
    }
}
