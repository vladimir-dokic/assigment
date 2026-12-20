using Assignment.Converters;
using Assignment.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace Assignment.Tests.ToDo
{
    [TestClass]
    [TestCategory("Unit")]
    public class PriorityColorsTests
    {
        [TestMethod]
        public void GetBrush_Priority1_IsRed() => Assert.AreSame(Brushes.Red, PriorityColors.GetBrush(1));

        [TestMethod]
        public void GetBrush_Priority2_IsYellow() => Assert.AreSame(Brushes.Yellow, PriorityColors.GetBrush(2));

        [TestMethod]
        public void GetBrush_Priority3_IsGreen() => Assert.AreSame(Brushes.Green, PriorityColors.GetBrush(3));

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(4)]
        [DataRow(-1)]
        public void GetBrush_UnknownPriority_Throws(int priority)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => PriorityColors.GetBrush(priority));
        }

        [DataTestMethod]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void Converter_ReturnsSameBrushAsMapping(int priority)
        {
            var converter = new PriorityToBrushConverter();

            object result = converter.Convert(priority, typeof(Brush), null, CultureInfo.InvariantCulture);

            Assert.AreSame(PriorityColors.GetBrush(priority), result);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(7)]
        public void Converter_UnknownPriority_ReturnsUnsetValue(int priority)
        {
            var converter = new PriorityToBrushConverter();

            object result = converter.Convert(priority, typeof(Brush), null, CultureInfo.InvariantCulture);

            Assert.AreSame(DependencyProperty.UnsetValue, result);
        }

        [TestMethod]
        public void Converter_NonIntValue_ReturnsUnsetValue()
        {
            var converter = new PriorityToBrushConverter();

            Assert.AreSame(DependencyProperty.UnsetValue, converter.Convert("1", typeof(Brush), null, CultureInfo.InvariantCulture));
            Assert.AreSame(DependencyProperty.UnsetValue, converter.Convert(null, typeof(Brush), null, CultureInfo.InvariantCulture));
        }
    }
}
