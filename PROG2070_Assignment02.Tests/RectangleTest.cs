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
            int expected = 1;                           // Set width to 1

            // Act
            int actual = rect.SetWidth(1);

            // Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void SetWidth_WidthInput2000_Returns2000() 
        {
            //Arrange
            Rectangle rect = new Rectangle();   // length=1, width=1
            int expected = 2000;                // Set width to 2000

            //Act
            int actual = rect.SetWidth(2000);

            //Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void SetWidth_WidthInput4500_Returns4500()
        {
            //Arrange
            Rectangle rect = new Rectangle();   // length=1, width=1
            int expected = 4500;                // Set width to 4500(max BVA value)

            //Act
            int actual = rect.SetWidth(expected);

            //Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void GetPerimeter_Length1Width1_Returns4()
        {
            //Arrange
            Rectangle rect = new Rectangle(1,1);    // length=1, width=1
            int expected = 2 * (1 + 1);             // 2 * (length + width) = 4

            //Act
            int actual = rect.GetPerimeter();

            //Assert
            Assert.That(actual, Is.EqualTo(expected));

        }


        [Test]
        public void GetPerimeter_Length1500Width2500_Returns8000()
        {
            //Arrange
            Rectangle rect = new Rectangle(1500, 2500);    // length=1500, width=2500
            int expected = 2 * (1500 + 2500);              // 2 * (length + width) = 8000

            //Act
            int actual = rect.GetPerimeter();

            //Assert
            Assert.That(actual, Is.EqualTo(expected));

        }

        [Test]
        public void GetPerimeter_Length4500Width4500_Returns18000()
        {
            //Arrange
            Rectangle rect = new Rectangle(4500, 4500);    // length=4500, width=4500
            int expected = 2 * (4500 + 4500);              // 2 * (length + width) = 18000

            //Act
            int actual = rect.GetPerimeter();             

            //Assert
            Assert.That(actual, Is.EqualTo(expected));

        }

        [Test]
        public void GetArea_Length1Width1_Returns1()
        {
            //Arrange
            Rectangle rect = new Rectangle(1, 1);   // length=1, width=1
            int expected = 1 * 1;                   // length * width = 1

            //Act
            int actual = rect.GetArea();            

            //Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void GetArea_Length1800Width3000_Returns5400000()
        {
            //Arrange
            Rectangle rect = new Rectangle(1800, 3000);   // length=1800, width=3000
            int expected = 1800 * 3000;                   // length * width = 5400000

            //Act
            int actual = rect.GetArea();                  

            //Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void GetArea_Length4500Width4500_Returns20250000()
        {
            //Arrange
            Rectangle rect = new Rectangle(4500, 4500);   // length=4500, width=4500
            int expected = 4500 * 4500;                   // length * width = 20250000

            //Act
            int actual = rect.GetArea();                  

            //Assert
            Assert.That(actual, Is.EqualTo(expected));
        }

    }
}
