using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Day2;
using NUnit.Framework;
using static Day2.ProductClass;

namespace Day2UnitTesting
{
    [TestFixture]
   public class ProductUnitTests
    {
        Product product;
        [SetUp]
        public void SetUp()
        {
            product = new Product();
        }
        [TearDown]
        public void TearDown()
        {
            //dispose objects
        }
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {

        }
        [OneTimeTearDown]
        public void OneTimetearDown()
        {

        }
        [Test]
        [Category("FirstClass")]
         //  [Ignore("For Development Changes")]
        // [Ignore("For Development Changes",Until ="2026-2-22 8:10PM")]
        public void CheckProductFirstClass()
        {
           // Product product = new Product();
            var result = product.ReturnProductClassBasedOnPrice(1050);
            Assert.That(result,Is.EqualTo(ProductClassEnum.FirstClass.ToString()));
        }
        [Test]
        [Category("SecondClass")]

        public void CheckProductSecondClass()
        {
           // Product product = new Product();
            var result = product.ReturnProductClassBasedOnPrice(800);
            Assert.That(result, Is.EqualTo(ProductClassEnum.SecondClass.ToString()));
        }
    }
}
