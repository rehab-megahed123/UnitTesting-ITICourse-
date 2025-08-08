using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Day1.Project;
using NUnit.Framework;

namespace Day1.UnitTests
{
    [TestFixture] 
    public class product_UnitTests
    {
        [Test]
        public void Test_Has_Name_Property()
        {
            Product product = new Product();
            Assert.That(product, Has.Property("Name"));
        }
        
    }
}
