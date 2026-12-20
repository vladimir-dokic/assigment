using Assignment.Models;
using Assignment.Services;
using Assignment.ViewModels;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace Assignment.Tests.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class ToDoOrderingTests
    {
        private static ToDoListViewModel CreateList(params string[] existing)
        {
            // "1a" = name "a", priority 1
            var list = new ToDoListViewModel();
            foreach (string spec in existing)
                list.Items.Add(Item(spec));
            return list;
        }

        private static ToDoItem Item(string spec) => new ToDoItem(spec, int.Parse(spec.Substring(0, 1)));

        private static string[] Names(ToDoListViewModel list) => list.Items.Select(i => i.Name).ToArray();

        [TestMethod]
        public void Add_Priority1_GoesAfterLastPriority1AndBeforeFirstPriority2()
        {
            var list = CreateList("1a", "1b", "2a", "3a");

            list.Add(Item("1c"));

            CollectionAssert.AreEqual(new[] { "1a", "1b", "1c", "2a", "3a" }, Names(list));
        }

        [TestMethod]
        public void Add_Priority2_GoesAfterLastPriority2AndBeforeFirstPriority3()
        {
            var list = CreateList("1a", "2a", "2b", "3a");

            list.Add(Item("2c"));

            CollectionAssert.AreEqual(new[] { "1a", "2a", "2b", "2c", "3a" }, Names(list));
        }

        [TestMethod]
        public void Add_Priority3_GoesToTheEnd()
        {
            var list = CreateList("1a", "2a", "3a");

            list.Add(Item("3b"));

            CollectionAssert.AreEqual(new[] { "1a", "2a", "3a", "3b" }, Names(list));
        }

        [TestMethod]
        public void Add_ToEmptyList_AddsTheItem()
        {
            var list = CreateList();

            list.Add(Item("2a"));

            CollectionAssert.AreEqual(new[] { "2a" }, Names(list));
        }

        [TestMethod]
        public void Add_Priority1_WithNoPriority1Items_GoesToTheFront()
        {
            var list = CreateList("2a", "3a");

            list.Add(Item("1a"));

            CollectionAssert.AreEqual(new[] { "1a", "2a", "3a" }, Names(list));
        }

        [TestMethod]
        public void Add_Priority2_WithNoPriority2Items_GoesBetween1sAnd3s()
        {
            var list = CreateList("1a", "3a");

            list.Add(Item("2a"));

            CollectionAssert.AreEqual(new[] { "1a", "2a", "3a" }, Names(list));
        }

        [TestMethod]
        public void Add_Priority2_WithOnlyPriority1Items_GoesToTheEnd()
        {
            var list = CreateList("1a", "1b");

            list.Add(Item("2a"));

            CollectionAssert.AreEqual(new[] { "1a", "1b", "2a" }, Names(list));
        }

        [TestMethod]
        public void Add_Priority1_WithOnlyPriority3Items_GoesToTheFront()
        {
            var list = CreateList("3a", "3b");

            list.Add(Item("1a"));

            CollectionAssert.AreEqual(new[] { "1a", "3a", "3b" }, Names(list));
        }

        [TestMethod]
        public void Add_ItemsWithSamePriority_KeepSubmitOrder()
        {
            var list = CreateList();

            list.Add(Item("2first"));
            list.Add(Item("2second"));
            list.Add(Item("2third"));

            CollectionAssert.AreEqual(new[] { "2first", "2second", "2third" }, Names(list));
        }

        [TestMethod]
        public void Add_MixedSequence_EndsUpGroupedByPriorityInSubmitOrder()
        {
            var list = CreateList();

            foreach (string spec in new[] { "3a", "1a", "2a", "3b", "1b", "2b", "1c" })
                list.Add(Item(spec));

            CollectionAssert.AreEqual(
                new[] { "1a", "1b", "1c", "2a", "2b", "3a", "3b" },
                Names(list));
        }

        [DataTestMethod]
        [DataRow(1, new int[0], 0)]
        [DataRow(3, new int[0], 0)]
        [DataRow(1, new[] { 1, 2, 3 }, 1)]
        [DataRow(2, new[] { 1, 2, 3 }, 2)]
        [DataRow(3, new[] { 1, 2, 3 }, 3)]
        [DataRow(1, new[] { 2, 3 }, 0)]
        [DataRow(2, new[] { 1 }, 1)]
        public void GetInsertIndex_ReturnsExpectedPosition(int priority, int[] existingPriorities, int expected)
        {
            List<ToDoItem> items = existingPriorities.Select(p => new ToDoItem("x", p)).ToList();

            Assert.AreEqual(expected, ToDoOrdering.GetInsertIndex(items, priority));
        }
    }
}
