using System.Linq;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.Integration.ToDo
{
    /// <summary>The real submit form and the real list wired together exactly as the application does it.</summary>
    [TestClass]
    [TestCategory("Integration")]
    public class ToDoIntegrationTests
    {
        private static void Submit(ToDoListViewModel list, string name, int priority)
        {
            ToDoSubmitViewModel form = list.ToDoSubmitViewModel;
            form.ItemName = name;
            form.SelectedPriority = priority;
            form.SubmitCommand.Execute(null);
        }

        [TestMethod]
        public void SubmittedItems_EndUpInTheListInPriorityOrder()
        {
            var list = new ToDoListViewModel();

            Submit(list, "write report", 3);
            Submit(list, "fix prod bug", 1);
            Submit(list, "reply to email", 2);
            Submit(list, "water plants", 3);
            Submit(list, "call client", 1);
            Submit(list, "book room", 2);

            CollectionAssert.AreEqual(
                new[] { "fix prod bug", "call client", "reply to email", "book room", "write report", "water plants" },
                list.Items.Select(i => i.Name).ToArray());
            CollectionAssert.AreEqual(
                new[] { 1, 1, 2, 2, 3, 3 },
                list.Items.Select(i => i.Priority).ToArray());
        }

        [TestMethod]
        public void InvalidSubmissions_AreNotAddedToTheList()
        {
            var list = new ToDoListViewModel();

            Submit(list, "", 1);
            Submit(list, "no priority", 0);
            Submit(list, "valid", 2);

            Assert.AreEqual(1, list.Items.Count);
            Assert.AreEqual("valid", list.Items[0].Name);
        }

        [TestMethod]
        public void Form_IsClearedAfterSubmit_SoTheNextItemCanBeEntered()
        {
            var list = new ToDoListViewModel();

            Submit(list, "first", 2);

            Assert.AreEqual(string.Empty, list.ToDoSubmitViewModel.ItemName);
            Assert.IsFalse(list.ToDoSubmitViewModel.SubmitCommand.CanExecute(null),
                           "an empty name must not be submittable");
        }
    }
}
