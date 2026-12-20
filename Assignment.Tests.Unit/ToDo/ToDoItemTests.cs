using Assignment.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Assignment.Tests.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoItemTests
    {
        [TestMethod]
        public void Constructor_StoresNameAndPriority()
        {
            var item = new ToDoItem("Write tests", 2);

            Assert.AreEqual("Write tests", item.Name);
            Assert.AreEqual(2, item.Priority);
        }

        [DataTestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        public void Constructor_BlankName_Throws(string name)
        {
            Assert.ThrowsException<ArgumentException>(() => new ToDoItem(name, 1));
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(4)]
        public void Constructor_PriorityOutOfRange_Throws(int priority)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new ToDoItem("x", priority));
        }
    }
}
