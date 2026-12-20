using Assignment.Models;
using Assignment.Tests.Helpers;
using Assignment.ViewModels;
using Caliburn.Micro;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading;
using System.Threading.Tasks;

namespace Assignment.Tests.Shell
{
    [TestClass]
    [TestCategory("Unit")]
    public class ShellViewModelTests
    {
        private FakeWorkerRunner _firstRunner;

        // A Caliburn conductor only activates its items while it is active itself
        // (the application does this when it displays the root view).
        private async Task<ShellViewModel> CreateActiveShellAsync()
        {
            _firstRunner = new FakeWorkerRunner();
            var shell = new ShellViewModel(
                () => new LoadersViewModel(new FixedDurationProvider(30), _firstRunner),
                () => new ToDoListViewModel());
            await ((IActivate)shell).ActivateAsync(CancellationToken.None);
            return shell;
        }

        [TestMethod]
        public async Task LoadersCommand_ShowsLoaders_AndStartsTheThreads()
        {
            var shell = await CreateActiveShellAsync();

            shell.LoadersCommand.Execute(null);

            Assert.IsInstanceOfType(shell.ActiveItem, typeof(LoadersViewModel));
            Assert.AreEqual(1, _firstRunner.StartCallCount);
        }

        [TestMethod]
        public async Task ToDoListCommand_ShowsToDoList()
        {
            var shell = await CreateActiveShellAsync();

            shell.ToDoListCommand.Execute(null);

            Assert.IsInstanceOfType(shell.ActiveItem, typeof(ToDoListViewModel));
        }

        [TestMethod]
        public async Task SwitchingAwayFromLoaders_StopsTheThreads()
        {
            var shell = await CreateActiveShellAsync();
            shell.LoadersCommand.Execute(null);

            shell.ToDoListCommand.Execute(null);

            Assert.IsTrue(_firstRunner.IsDisposed);
        }

        [TestMethod]
        public async Task ToDoItems_SurviveSwitchingToLoadersAndBack()
        {
            var shell = await CreateActiveShellAsync();
            shell.ToDoListCommand.Execute(null);
            var list = (ToDoListViewModel)shell.ActiveItem;
            list.Add(new ToDoItem("keep me", 2));

            shell.LoadersCommand.Execute(null);
            shell.ToDoListCommand.Execute(null);

            Assert.AreSame(list, shell.ActiveItem);
            Assert.AreEqual(1, ((ToDoListViewModel)shell.ActiveItem).Items.Count);
        }

        [TestMethod]
        public async Task LoadersCommand_WhenAlreadyShown_DoesNotRestartTheThreads()
        {
            var shell = await CreateActiveShellAsync();
            shell.LoadersCommand.Execute(null);
            object first = shell.ActiveItem;

            shell.LoadersCommand.Execute(null);

            Assert.AreSame(first, shell.ActiveItem);
            Assert.AreEqual(1, _firstRunner.StartCallCount);
        }
    }
}
