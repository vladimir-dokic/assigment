using Assignment.Services;
using Assignment.Tests.Helpers;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Assignment.Tests.Loaders
{
    // Tests the logic of LoadersViewModel. The runner is a fake, so nothing runs in the background.

    [TestClass]
    [TestCategory("Unit")]
    public class LoadersViewModelTests
    {
        private static LoadersViewModel CreateViewModel(FakeWorkerRunner runner = null, params int[] durations)
        {
            return new LoadersViewModel(
                new FixedDurationProvider(durations.Length == 0 ? new[] { 50 } : durations),
                runner ?? new FakeWorkerRunner());
        }

        [TestMethod]
        public void Threads_OnInitialization_ContainsExactlyThree()
        {
            // Arrange + Act
            var vm = CreateViewModel();

            // Assert
            Assert.AreEqual(3, vm.Threads.Count);
        }

        [TestMethod]
        public void TotalProgress_WhenOneThreadCancelled_ExcludesCancelledThread()
        {
            // Arrange: Duration 50 -> Elapsed 20/30/40 gives 40%, 60%, 80%
            var vm = CreateViewModel();
            vm.Threads[0].Elapsed = 20;
            vm.Threads[1].Elapsed = 30;
            vm.Threads[2].Elapsed = 40;

            vm.Threads[0].Cancel();

            // Act
            double result = vm.TotalProgress;

            // Assert: average of the two active threads (60 + 80) / 2
            Assert.AreEqual(70.0, result);
        }

        [TestMethod]
        public void TotalProgress_WhenAllThreadsCancelled_ReturnsZero()
        {
            // Arrange
            var vm = CreateViewModel();
            vm.Threads[0].Elapsed = 20;
            vm.Threads[0].Cancel();
            vm.Threads[1].Cancel();
            vm.Threads[2].Cancel();

            // Act
            double result = vm.TotalProgress;

            // Assert
            Assert.AreEqual(0.0, result);
        }

        // ---- additional tests ----

        [TestMethod]
        public void TotalProgress_WhenNothingStarted_IsZero()
        {
            Assert.AreEqual(0.0, CreateViewModel().TotalProgress);
        }

        [TestMethod]
        public void TotalProgress_WithNoCancelledThreads_IsAverageOfAll()
        {
            var vm = CreateViewModel();
            vm.Threads[0].Elapsed = 0;
            vm.Threads[1].Elapsed = 25;
            vm.Threads[2].Elapsed = 50;

            Assert.AreEqual(50.0, vm.TotalProgress);
        }

        [TestMethod]
        public void TotalProgress_AveragesThreadsOfDifferentDurations()
        {
            // 5/10 = 50%, 10/20 = 50%, 30/30 = 100%
            var vm = CreateViewModel(null, 10, 20, 30);
            vm.Threads[0].Elapsed = 5;
            vm.Threads[1].Elapsed = 10;
            vm.Threads[2].Elapsed = 30;

            Assert.AreEqual((50.0 + 50.0 + 100.0) / 3, vm.TotalProgress, 1e-9);
        }

        [TestMethod]
        public void TotalProgress_ThreadCancelledAt100Percent_IsExcluded()
        {
            var vm = CreateViewModel();
            vm.Threads[0].Elapsed = 50;
            vm.Threads[1].Elapsed = 0;
            vm.Threads[2].Elapsed = 0;
            vm.Threads[0].Cancel();

            Assert.AreEqual(0.0, vm.TotalProgress);
        }

        [TestMethod]
        public void TotalProgress_WhenThreadProgresses_RaisesPropertyChanged()
        {
            var vm = CreateViewModel();
            var changed = new List<string>();
            vm.PropertyChanged += (s, e) => changed.Add(e.PropertyName);

            vm.Threads[1].Tick();

            CollectionAssert.Contains(changed, nameof(LoadersViewModel.TotalProgress));
        }

        [TestMethod]
        public void TotalProgress_WhenThreadCancelled_RaisesPropertyChanged()
        {
            var vm = CreateViewModel();
            var changed = new List<string>();
            vm.PropertyChanged += (s, e) => changed.Add(e.PropertyName);

            vm.Threads[1].Cancel();

            CollectionAssert.Contains(changed, nameof(LoadersViewModel.TotalProgress));
        }

        [TestMethod]
        public void Threads_GetDurationsFromProvider_AndAreNumberedFromOne()
        {
            var vm = CreateViewModel(null, 11, 22, 33);

            CollectionAssert.AreEqual(new[] { 11, 22, 33 }, new[] { vm.Threads[0].Duration, vm.Threads[1].Duration, vm.Threads[2].Duration });
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new[] { vm.Threads[0].Number, vm.Threads[1].Number, vm.Threads[2].Number });
        }

        [TestMethod]
        public void CancelCommand_CancelsOnlyTheGivenThread()
        {
            var vm = CreateViewModel();

            vm.CancelCommand.Execute(vm.Threads[1]);

            Assert.IsTrue(vm.Threads[0].IsActive);
            Assert.IsFalse(vm.Threads[1].IsActive);
            Assert.IsTrue(vm.Threads[2].IsActive);
        }

        [TestMethod]
        public void Constructor_DoesNotStartTheRunner()
        {
            var runner = new FakeWorkerRunner();

            CreateViewModel(runner);

            Assert.AreEqual(0, runner.StartCallCount);
        }

        [TestMethod]
        public async Task Activate_StartsRunnerWithAllThreads_Once()
        {
            var runner = new FakeWorkerRunner();
            var vm = CreateViewModel(runner);

            await ((IActivate)vm).ActivateAsync(CancellationToken.None);
            await ((IActivate)vm).ActivateAsync(CancellationToken.None);

            Assert.AreEqual(1, runner.StartCallCount);
            CollectionAssert.AreEqual(new List<object>(vm.Threads), new List<object>(runner.StartedWorkers));
        }

        [TestMethod]
        public async Task Close_DisposesRunner()
        {
            var runner = new FakeWorkerRunner();
            var vm = CreateViewModel(runner);
            await ((IActivate)vm).ActivateAsync(CancellationToken.None);

            await ((IDeactivate)vm).DeactivateAsync(true, CancellationToken.None);

            Assert.IsTrue(runner.IsDisposed);
        }
    }
}
