using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PROG2070_Assignment02;

namespace PROG2070_Assignment02.Test
{
    [TestClass]
    public class RectangleTest
    {
        [TestMethod]
        public void SetWidth_ValidValue_WidthUpdated()
        {
            // Arrange
            var r = new Rectangle();

            // Act
            r.SetWidth(7);

            // Assert
            Assert.AreEqual(7, r.GetWidth());
        }
    }
}
