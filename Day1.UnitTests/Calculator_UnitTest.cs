using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Day1;
using Day1.Project;
using System.Data.SqlTypes;



namespace Day1.UnitTests
{
  [TestFixture]
  public  class Calculator_UnitTest
    {
        [Test]
        public void Add_int_TestPositiveNumbers()
        {
            // AAA
            //Arrange
            Calculator calc = new Calculator();
            //Act
           var result= calc.Add_int(5, 6);
            //Assert
            // Assert.That(result, Is.EqualTo(11));
            //Assert.AreEqual(11,result);   // مش شغاله
            Assert.That(result, Is.Not.EqualTo(30));

        }
        [Test]
        public void TestReferences()
        {
            //Arrange
            Calculator calc1 = new Calculator();
            Calculator calc2 = calc1;
            Calculator calc3 = new Calculator();
            //Assert
            // Assert.That(calc1, Is.SameAs(calc2));
            // Assert.That(calc1, Is.Not.SameAs(calc2),"References are the same");
            Assert.That(calc1, Is.SameAs(calc2), "References are not the same");


        }
        [Test]
        public void Div_DoubleTest()
        {
            Calculator calc = new Calculator();
            var result = calc.Div_Double(1, 3);
            Assert.That(result, Is.EqualTo(0.33).Within(.004), "The Expected is 1/3");

        }
        [Test]
        public void Div_Floatnumbers_by_Zero()
        {
            Calculator calc = new Calculator();
            //The First way to Test Devide By Zero

            //Assert.Throws<DivideByZeroException>(() =>
            //{
            //    var result = calc.Div_Double(1, 0);
            //}

            //);

            //The Second way to Test Devide By Zero
            Assert.That(() =>
            {
                calc.Div_Double(1, 0);

            },Throws.TypeOf<DivideByZeroException>());

        }
        [Test]
        public void Test_Collection_Number_OfItems()
        {
            var names = new[] { "Ahmed" ,"Sara" ,"Rehab" ,"Fatma","Mariam" , "Ahmed"};
            //Assert.That(names,Has.Exactly(6).Items);
            //Assert.That(names, Is.Unique);
            //Assert.That(names, Is.Not.Empty);
            //Assert.That(names, Does.Contain("AHMED").IgnoreCase);
            //Assert.That(names, Has.Exactly(2).EqualTo("Ahmed").IgnoreCase.And.Exactly(1).EqualTo("Rehab"));
            Assert.That(names, Has.Exactly(2).Matches<string>(n => n.Contains("Ahm")));
        }

        [Test]
        public void Test_String()
        {
            string name = "Hanan";
            //Assert.That(name, Is.Not.Null);
            Assert.That(name, Does.StartWith("H").And.EndWith("n"));
        }
        [Test]
        public void Test_Boolean()
        {
            bool isActive = true;
            Assert.That(isActive, Is.True);
        }
        [Test]
        public void TestRange()
        {
            int i = 40;
            //Assert.That(i, Is.GreaterThan(30));
            //Assert.That(i, Is.GreaterThanOrEqualTo(30));
            Assert.That(i, Is.InRange(40, 50));
        }
    }
}
