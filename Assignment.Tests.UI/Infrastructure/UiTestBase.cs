using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Assignment.Tests.UI.Infrastructure
{
    /// <summary>
    /// Starts a fresh instance of the application for every test (so tests are independent) and closes it
    /// afterwards. When a test fails, a screenshot and a dump of the UI tree are attached to the results.
    /// </summary>
    public abstract class UiTestBase
    {
        private Application _app;
        private UIA3Automation _automation;

        public TestContext TestContext { get; set; }

        protected Window MainWindow { get; private set; }

        [TestInitialize]
        public void LaunchApplication()
        {
            // Assignment.exe is copied next to the tests through the project reference.
            string exe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assignment.exe");
            Assert.IsTrue(File.Exists(exe), "Application not found: " + exe);

            _app = Application.Launch(exe);
            _automation = new UIA3Automation();
            MainWindow = _app.GetMainWindow(_automation, TimeSpan.FromSeconds(30));
            Assert.IsNotNull(MainWindow, "The main window did not appear.");
        }

        [TestCleanup]
        public void CloseApplication()
        {
            try
            {
                if (TestContext.CurrentTestOutcome != UnitTestOutcome.Passed)
                    AttachDiagnostics();
            }
            catch
            {
                // Diagnostics must never hide the real test failure.
            }

            try { _app?.Close(); } catch { }
            try { _automation?.Dispose(); } catch { }
            try { _app?.Dispose(); } catch { }
        }

        // ---------- element helpers ----------

        protected AutomationElement Find(string automationId)
        {
            AutomationElement element = null;
            UiWait.Until(
                () => (element = FindOrNull(automationId)) != null,
                "element '" + automationId + "' to appear");
            return element;
        }

        protected AutomationElement FindOrNull(string automationId)
            => MainWindow.FindFirstDescendant(cf => cf.ByAutomationId(automationId));

        protected bool Exists(string automationId) => FindOrNull(automationId) != null;

        protected void WaitUntilGone(string automationId)
            => UiWait.Until(() => !Exists(automationId), "element '" + automationId + "' to disappear");

        /// <summary>Text shown by a label/text block (re-read on every call - never cached).</summary>
        protected string TextOf(string automationId) => Find(automationId).Name;

        protected void Click(string automationId)
        {
            Button button = Find(automationId).AsButton();
            UiWait.Until(() => button.IsEnabled, "button '" + automationId + "' to be enabled");
            button.Invoke();
        }

        protected static double ParsePercent(string text)
            => double.Parse(text.Trim().TrimEnd('%'), CultureInfo.InvariantCulture);

        // ---------- diagnostics ----------

        private void AttachDiagnostics()
        {
            string dir = TestContext.TestResultsDirectory ?? Path.GetTempPath();
            string baseName = TestContext.TestName + "_" + DateTime.Now.ToString("HHmmss");

            string screenshot = Path.Combine(dir, baseName + ".png");
            Capture.Screen().ToFile(screenshot);
            TestContext.AddResultFile(screenshot);

            string tree = Path.Combine(dir, baseName + ".ui-tree.txt");
            IEnumerable<string> lines = MainWindow.FindAllDescendants()
                .Select(e => string.Format("{0,-18} id='{1}' name='{2}'", e.ControlType, e.AutomationId, e.Name));
            File.WriteAllLines(tree, lines);
            TestContext.AddResultFile(tree);
        }
    }
}
