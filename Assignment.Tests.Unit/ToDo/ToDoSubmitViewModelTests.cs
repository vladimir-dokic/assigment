using Assignment.Models;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Assignment.Tests.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoSubmitViewModelTests
    {
        private static (ToDoSubmitViewModel vm, List<ToDoItem> submitted) Create()
        {
            var vm = new ToDoSubmitViewModel();
            var submitted = new List<ToDoItem>();
            vm.ItemSubmitted += (s, item) => submitted.Add(item);
            return (vm, submitted);
        }

        [TestMethod]
        public void Priorities_AreOneTwoThree()
        {
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, new ToDoSubmitViewModel().Priorities);
        }

        [TestMethod]
        public void Submit_CreatesItemWithEnteredNameAndPriority()
        {
            var (vm, submitted) = Create();
            vm.ItemName = "Buy milk";
            vm.SelectedPriority = 2;

            vm.SubmitCommand.Execute(null);

            Assert.AreEqual(1, submitted.Count);
            Assert.AreEqual("Buy milk", submitted[0].Name);
            Assert.AreEqual(2, submitted[0].Priority);
        }

        [TestMethod]
        public void Submit_TrimsTheName()
        {
            var (vm, submitted) = Create();
            vm.ItemName = "  Buy milk ";
            vm.SelectedPriority = 1;

            vm.SubmitCommand.Execute(null);

            Assert.AreEqual("Buy milk", submitted[0].Name);
        }

        [TestMethod]
        public void Submit_ClearsTheNameButKeepsThePriority()
        {
            var (vm, _) = Create();
            vm.ItemName = "Buy milk";
            vm.SelectedPriority = 3;

            vm.SubmitCommand.Execute(null);

            Assert.AreEqual(string.Empty, vm.ItemName);
            Assert.AreEqual(3, vm.SelectedPriority);
        }

        [DataTestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        public void Submit_WithBlankName_AddsNothing(string name)
        {
            var (vm, submitted) = Create();
            vm.ItemName = name;
            vm.SelectedPriority = 1;

            Assert.IsFalse(vm.SubmitCommand.CanExecute(null));
            vm.SubmitCommand.Execute(null);

            Assert.AreEqual(0, submitted.Count);
        }

        [TestMethod]
        public void Submit_WithoutPriority_AddsNothing()
        {
            var (vm, submitted) = Create();
            vm.ItemName = "Buy milk";

            Assert.IsFalse(vm.SubmitCommand.CanExecute(null));
            vm.SubmitCommand.Execute(null);

            Assert.AreEqual(0, submitted.Count);
        }

        [TestMethod]
        public void CanSubmit_WithNameAndPriority_IsTrue()
        {
            var (vm, _) = Create();
            vm.ItemName = "x";
            vm.SelectedPriority = 2;

            Assert.IsTrue(vm.CanSubmit);
            Assert.IsTrue(vm.SubmitCommand.CanExecute(null));
        }

        [TestMethod]
        public void ItemName_WhenChanged_RaisesPropertyChanged()
        {
            var (vm, _) = Create();
            var changed = new List<string>();
            vm.PropertyChanged += (s, e) => changed.Add(e.PropertyName);

            vm.ItemName = "abc";

            CollectionAssert.Contains(changed, nameof(ToDoSubmitViewModel.ItemName));
        }
    }
}
