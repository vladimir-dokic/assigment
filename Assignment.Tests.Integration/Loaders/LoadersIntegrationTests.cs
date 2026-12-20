using System;
using System.Threading;
using System.Threading.Tasks;
using Assignment.Services;
using Assignment.Tests.Integration.Helpers;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.Loaders
{
    /// <summary>
    /// LoadersViewModel + real runner + real background tasks. The tick interval is shortened
    /// (one "second" of progress = 20 ms) so a whole run takes well under a second. The tests wait for
    /// conditions, with a generous timeout, rather than sleeping for a fixed time.
    /// </summary>
    [TestClass]
    [TestCategory("Integration")]
    public class LoadersIntegrationTests
    {
        private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(20);

        private TaskWorkerRunner _runner;
        private LoadersViewModel _vm;

        [TestCleanup]
        public async Task Cleanup()
        {
            if (_vm != null)
                await ((IDeactivate)_vm).DeactivateAsync(true, CancellationToken.None);
            else
                _runner?.Dispose();
        }

        private async Task StartAsync(params int[] durations)
        {
            _runner = new TaskWorkerRunner(Tick);
            _vm = new LoadersViewModel(new FixedDurationProvider(durations), _runner);
            await ((IActivate)_vm).ActivateAsync(CancellationToken.None);
        }

        [TestMethod]
        public async Task Progress_GrowsOverTime_UntilItReaches100()
        {
            await StartAsync(5, 5, 5);

            Wait.Until(() => _vm.Threads[0].Elapsed >= 1, "first thread to make some progress");
            Assert.IsTrue(_vm.Threads[0].Progress > 0);

            Wait.Until(() => _vm.Threads[0].Progress >= 100, "first thread to complete");
            Assert.AreEqual(100.0, _vm.Threads[0].Progress);
        }

        [TestMethod]
        public async Task Progress_IsNeverDecreasing()
        {
            await StartAsync(30, 30, 30);
            double previous = 0;

            Wait.Until(() =>
            {
                double current = _vm.Threads[1].Progress;
                Assert.IsTrue(current >= previous, "progress went backwards");
                previous = current;
                return current >= 30;
            }, "second thread to reach 30%");
        }

        [TestMethod]
        public async Task CancelledThread_StopsProgressing_WhileOthersContinue()
        {
            await StartAsync(1000, 1000, 1000);
            Wait.Until(() => _vm.Threads[1].Elapsed >= 2, "second thread to start");

            _vm.CancelCommand.Execute(_vm.Threads[1]);
            int elapsedAtCancel = _vm.Threads[1].Elapsed;
            int otherAtCancel = _vm.Threads[0].Elapsed;

            // Another thread has demonstrably moved on, so the cancelled one had every chance to move too.
            Wait.Until(() => _vm.Threads[0].Elapsed >= otherAtCancel + 3, "other thread to keep progressing");

            Assert.AreEqual(elapsedAtCancel, _vm.Threads[1].Elapsed, "cancelled thread must not advance");
            Assert.IsFalse(_vm.Threads[1].IsActive);
        }

        [TestMethod]
        public async Task TotalProgress_Updates_AndMatchesAverageOfActiveThreads()
        {
            await StartAsync(1000, 1000, 1000);
            double initial = _vm.TotalProgress;

            Wait.Until(() => _vm.TotalProgress > initial, "total progress to change");

            _vm.Threads[0].Cancel();
            _vm.Threads[1].Cancel();

            // Only the third thread is active now, so Total equals its progress. Read both values
            // until they agree - the thread may tick between the two reads.
            Wait.Until(() => Math.Abs(_vm.TotalProgress - _vm.Threads[2].Progress) < 1e-9,
                       "total progress to equal the only active thread");
        }

        [TestMethod]
        public async Task TotalProgress_AfterAllThreadsCancelled_IsZero_AndStaysZero()
        {
            await StartAsync(1000, 1000, 1000);
            Wait.Until(() => _vm.TotalProgress > 0, "some progress");

            foreach (var thread in _vm.Threads)
                _vm.CancelCommand.Execute(thread);

            Assert.AreEqual(0.0, _vm.TotalProgress);
            await Task.Delay(TimeSpan.FromTicks(Tick.Ticks * 5));
            Assert.AreEqual(0.0, _vm.TotalProgress);
        }

        [TestMethod]
        public async Task Runner_Completion_FinishesWhenAllThreadsCompleteOrAreCancelled()
        {
            await StartAsync(3, 1000, 1000);
            _vm.Threads[1].Cancel();
            _vm.Threads[2].Cancel();

            Task finished = _runner.Completion;
            Assert.AreSame(finished, await Task.WhenAny(finished, Task.Delay(Wait.DefaultTimeout)),
                           "background tasks did not finish");
            Assert.AreEqual(100.0, _vm.Threads[0].Progress);
        }

        [TestMethod]
        public async Task ClosingTheScreen_StopsTheBackgroundThreads()
        {
            await StartAsync(1000, 1000, 1000);
            Wait.Until(() => _vm.Threads[0].Elapsed >= 1, "threads to start");

            await ((IDeactivate)_vm).DeactivateAsync(true, CancellationToken.None);

            Task finished = _runner.Completion;
            Assert.AreSame(finished, await Task.WhenAny(finished, Task.Delay(Wait.DefaultTimeout)),
                           "background tasks kept running after the screen was closed");
        }
    }
}
