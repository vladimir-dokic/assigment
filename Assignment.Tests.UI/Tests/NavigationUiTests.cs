using Assignment.Tests.UI.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Tests
{
    [TestClass]
    [TestCategory("UI")]
    public class NavigationUiTests : UiTestBase
    {
        [TestMethod]
        public void Application_Starts_WithBothButtonsVisible_AndNoScreenSelected()
        {
            Assert.AreEqual("Loaders", Find("LoadersButton").Name);
            Assert.AreEqual("To-Do List", Find("ToDoListButton").Name);

            Assert.IsFalse(Exists("TotalProgress"), "Loaders screen should not be shown yet");
            Assert.IsFalse(Exists("ToDoSubmitButton"), "To-Do screen should not be shown yet");
        }

        [TestMethod]
        public void Buttons_SwitchBetweenLoadersAndToDoScreens()
        {
            Click("LoadersButton");
            Find("TotalProgress");
            Assert.IsFalse(Exists("ToDoSubmitButton"));

            Click("ToDoListButton");
            Find("ToDoSubmitButton");
            WaitUntilGone("TotalProgress");

            Click("LoadersButton");
            Find("TotalProgress");
            WaitUntilGone("ToDoSubmitButton");
        }
    }
}
