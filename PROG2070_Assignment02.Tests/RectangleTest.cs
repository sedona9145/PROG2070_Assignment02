using NUnit.Framework;
using System;
using PROG2070_Assignment02;


namespace PROG2070_Assignment02.Tests
{
    [TestFixture]
    public class RectangleTest
    {
        [Test]
        public void SetWidth_WidthInput1_Returns1()
        {
            // Arrange
            Rectangle rect = new Rectangle(100, 200);   // length=100, width=200

            // Act
            int actual = rect.SetWidth(1);

            // Assert
            Assert.That(actual, Is.EqualTo(1));
        }

        [Test]
        public void SetWidth_WidthInput2000_Returns2000() 
        {
            //Arrange
            Rectangle rect = new Rectangle();   // length=1, width=1

            //Act
            int actual = rect.SetWidth(2000);

            //Assert
            Assert.That(actual, Is.EqualTo(2000));
        }

        [Test]
        public void SetWidth_WidthInput4500_Returns4500()
        {
            //Arrange
            Rectangle rect = new Rectangle();   // length=1, width=1

            //Act
            int actual = rect.SetWidth(4500);

            //Assert
            Assert.That(actual, Is.EqualTo(4500));
        }

        [Test]
        public void GetPerimeter_Length1Width1_Returns4()
        {
            //Arrange
            Rectangle rect = new Rectangle(1,1);    // length=1, width=1

            //Act
            int actual = rect.GetPerimeter();

            //Assert
            Assert.That(actual, Is.EqualTo(4));

        }


        [Test]
        public void GetPerimeter_Length1500Width2500_Returns8000()
        {
            //Arrange
            Rectangle rect = new Rectangle(1500, 2500);    // length=1500, width=2500

            //Act
            int actual = rect.GetPerimeter();              // 2 * (1500 + 2500) = 8000

            //Assert
            Assert.That(actual, Is.EqualTo(8000));

        }

        [Test]
        public void GetPerimeter_Length4500Width4500_Returns18000()
        {
            //Arrange
            Rectangle rect = new Rectangle(4500, 4500);    // length=4500, width=4500

            //Act
            int actual = rect.GetPerimeter();              // 2 * (4500 + 4500) = 18000

            //Assert
            Assert.That(actual, Is.EqualTo(18000));

        }

        [Test]
        public void GetArea_Length1Width1_Returns1()
        {
            //Arrange
            Rectangle rect = new Rectangle(1, 1);   // length=1, width=1

            //Act
            int actual = rect.GetArea();            // 1 * 1 = 1

            //Assert
            Assert.That(actual, Is.EqualTo(1));
        }

        [Test]
        public void GetArea_Length1800Width3000_Returns5400000()
        {
            //Arrange
            Rectangle rect = new Rectangle(1800, 3000);   // length=1800, width=3000

            //Act
            int actual = rect.GetArea();                  // 1800 * 3000 = 5400000

            //Assert
            Assert.That(actual, Is.EqualTo(5400000));
        }

        [Test]
        public void GetArea_Length4500Width4500_Returns20250000()
        {
            //Arrange
            Rectangle rect = new Rectangle(4500, 4500);   // length=4500, width=4500

            //Act
            int actual = rect.GetArea();                  // 4500 * 4500 = 20250000

            //Assert
            Assert.That(actual, Is.EqualTo(20250000));
        }

    }
}
