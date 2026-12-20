using System;
using Assignment.Tests.UI.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Tests
{
    /// <summary>
    /// The application uses its real timings (random 10-50 s per thread), so these tests never assert exact
    /// numbers: they wait for the screen to reach a state and check relations between the values.
    /// Each test finishes in a few seconds, which is shorter than the shortest possible thread (10 s).
    /// </summary>
    [TestClass]
    [TestCategory("UI")]
    public class LoadersUiTests : UiTestBase
    {
        private double ThreadProgress(int number) => ParsePercent(TextOf("ThreadProgress_" + number));

        private string ThreadStatus(int number) => TextOf("ThreadStatus_" + number);

        private double TotalProgress() => ParsePercent(TextOf("TotalProgress"));

        private void OpenLoaders()
        {
            Click("LoadersButton");
            Find("TotalProgress");
        }

        [TestMethod]
        public void Loaders_ShowsThreeThreads_EachWithProgressAndCancelButton()
        {
            OpenLoaders();

            for (int number = 1; number <= 3; number++)
            {
                double progress = ThreadProgress(number);
                Assert.IsTrue(progress >= 0 && progress <= 100, "thread " + number + " progress: " + progress);
                Assert.AreEqual("Running", ThreadStatus(number));
                Assert.IsTrue(Find("CancelThread_" + number).IsEnabled);
            }

            Assert.IsFalse(Exists("ThreadProgress_4"), "exactly three threads are expected");
        }

        [TestMethod]
        public void Loaders_ProgressIncreasesOverTime()
        {
            OpenLoaders();
            double first = ThreadProgress(1);

            UiWait.Until(() => ThreadProgress(1) > first, "thread 1 progress to increase above " + first);
            UiWait.Until(() => TotalProgress() > 0, "total progress to become positive");
        }

        [TestMethod]
        public void Cancel_StopsOnlyTheCancelledThread()
        {
            OpenLoaders();
            UiWait.Until(() => ThreadProgress(2) > 0, "thread 2 to start");

            Click("CancelThread_2");
            UiWait.Until(() => ThreadStatus(2) == "Cancelled", "thread 2 to show 'Cancelled'");
            Assert.IsFalse(Find("CancelThread_2").IsEnabled, "a cancelled thread cannot be cancelled again");

            double frozen = ThreadProgress(2);
            double otherBefore = ThreadProgress(1);

            // Thread 1 is still running, so thread 2 has had every chance to move - and must not have.
            UiWait.Until(() => ThreadProgress(1) > otherBefore, "thread 1 to keep progressing");
            Assert.AreEqual(frozen, ThreadProgress(2), "cancelled thread must not progress");
            Assert.AreEqual("Running", ThreadStatus(1));
            Assert.AreEqual("Running", ThreadStatus(3));
        }

        [TestMethod]
        public void TotalProgress_IsAverageOfActiveThreads_AndZeroWhenAllCancelled()
        {
            OpenLoaders();
            UiWait.Until(() => TotalProgress() > 0, "progress to start");

            Click("CancelThread_1");
            UiWait.Until(() => ThreadStatus(1) == "Cancelled", "thread 1 to be cancelled");

            // Total = average of threads 2 and 3. Threads tick while we read, so retry until one
            // consistent snapshot is seen; the tolerance covers display rounding (whole percents).
            UiWait.Until(
                () => Math.Abs((ThreadProgress(2) + ThreadProgress(3)) / 2 - TotalProgress()) <= 1.0,
                "total progress to equal the average of the two active threads");

            Click("CancelThread_2");
            Click("CancelThread_3");
            UiWait.Until(() => ThreadStatus(2) == "Cancelled" && ThreadStatus(3) == "Cancelled", "all threads cancelled");

            UiWait.Until(() => TotalProgress() == 0, "total progress to be 0% when all threads are cancelled");
            Assert.AreEqual("0%", TextOf("TotalProgress"));
        }
    }
}
