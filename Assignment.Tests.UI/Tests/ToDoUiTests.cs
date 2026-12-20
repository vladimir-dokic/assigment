using System.Collections.Generic;
using System.Linq;
using Assignment.Tests.UI.Infrastructure;
using FlaUI.Core.AutomationElements;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Tests
{
    [TestClass]
    [TestCategory("UI")]
    public class ToDoUiTests : UiTestBase
    {
        private void OpenToDo()
        {
            Click("ToDoListButton");
            Find("ToDoSubmitButton");
        }

        private List<string> ItemTexts(string automationId)
            => Find("ToDoItemsList")
                .FindAllDescendants(cf => cf.ByAutomationId(automationId))
                .Select(e => e.Name)
                .ToList();

        private void SelectPriority(int priority)
        {
            UiWait.Until(() =>
            {
                Find("ToDoPriorityComboBox").AsComboBox().Select(priority - 1);
                return true;
            }, "priority " + priority + " to be selected from the dropdown");
        }

        private void Submit(string name, int priority)
        {
            int before = ItemTexts("ToDoItemName").Count;

            // Typing like a user: name, then priority from the dropdown, then Submit.
            Find("ToDoNameTextBox").AsTextBox().Text = name;
            SelectPriority(priority);
            Click("ToDoSubmitButton");

            UiWait.Until(() => ItemTexts("ToDoItemName").Count == before + 1, "'" + name + "' to appear in the list");
        }

        [TestMethod]
        public void AddedItems_AreShownInPriorityOrder_WithTheirPriority()
        {
            OpenToDo();

            Submit("write report", 3);
            Submit("fix prod bug", 1);
            Submit("reply to email", 2);
            Submit("water plants", 3);
            Submit("call client", 1);

            CollectionAssert.AreEqual(
                new[] { "fix prod bug", "call client", "reply to email", "write report", "water plants" },
                ItemTexts("ToDoItemName"));
            CollectionAssert.AreEqual(
                new[] { "1", "1", "2", "3", "3" },
                ItemTexts("ToDoItemPriority"));
        }

        [TestMethod]
        public void SubmitButton_IsEnabledOnlyWithNameAndPriority()
        {
            OpenToDo();
            Button submit = Find("ToDoSubmitButton").AsButton();
            Assert.IsFalse(submit.IsEnabled, "nothing entered yet");

            Find("ToDoNameTextBox").AsTextBox().Text = "only a name";
            Assert.IsFalse(Find("ToDoSubmitButton").IsEnabled, "priority missing");

            SelectPriority(1);
            UiWait.Until(() => Find("ToDoSubmitButton").IsEnabled, "submit to be enabled with name and priority");

            Find("ToDoNameTextBox").AsTextBox().Text = "   ";
            UiWait.Until(() => !Find("ToDoSubmitButton").IsEnabled, "submit to be disabled for a blank name");
        }

        [TestMethod]
        public void Submit_ClearsTheNameField_AndKeepsItemsAddedSoFar()
        {
            OpenToDo();

            Submit("first", 2);

            UiWait.Until(() => Find("ToDoNameTextBox").AsTextBox().Text == string.Empty, "name field to be cleared");
            Assert.AreEqual(1, ItemTexts("ToDoItemName").Count);
        }
    }
}
