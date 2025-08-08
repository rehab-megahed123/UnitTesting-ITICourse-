using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Day2;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Day2UnitTesting
{
    [TestFixture]
   public class EmployeeUnitTesting
    {
        private Employee emp;
        [SetUp]
        public void SetUp()
        {
            emp = new Employee();
        }
        //[Test]
        //public void CheckSeniorOrNotToAgeEqualTo60()
        //{
        //    var res = emp.IsSeniorCitizen(60);
        //    Assert.That(res, Is.EqualTo(true));

        //}
        //[Test]
        //public void CheckSeniorOrNotToAgeLessThan60()
        //{
        //    var res = emp.IsSeniorCitizen(50);
        //    Assert.That(res, Is.EqualTo(false));

        //}
        //[Test]
        //public void CheckSeniorOrNotToAgeGreaterThan60()
        //{
        //    var res = emp.IsSeniorCitizen(80);
        //    Assert.That(res, Is.EqualTo(true));

        //}

        //[Test]
        //[TestCase(60,true)]
        //[TestCase(70,true)]
        //[TestCase(50,false)]
        //public void CheckSeniorOrNot(int age,bool expectedvalue)
        //{
        //    var res = emp.IsSeniorCitizen(age);
        //    Assert.That(res, Is.EqualTo(expectedvalue));

        //}

        //[Test]
        //[TestCase(60, ExpectedResult =true)]
        //[TestCase(70, ExpectedResult =true)]
        //[TestCase(50, ExpectedResult =true)]
        //public bool CheckSeniorOrNot(int age)
        //{
        //    return emp.IsSeniorCitizen(age);

        //}
        [Test]
        [TestCaseSource(typeof(TestData))]
        public bool CheckSeniorOrNot(int age)
        {
            return emp.IsSeniorCitizen(age);

        }
        //[Test]
        //[Sequential]      without this (6 test cases)
        //public void CheckSeniorOrNot([Values(50,60,70)]int age, [Values(false,true,true)]bool expectedvalue)
        //{
        //    var res = emp.IsSeniorCitizen(age);
        //    Assert.That(res, Is.EqualTo(expectedvalue));

        //}
        //[Test]
        //start :20   end:100  step:2
        //public void CheckSeniorOrNot([Range(20,100,2)] int age, [Values(false)] bool expectedvalue)
        //{
        //    var res = emp.IsSeniorCitizen(age);
        //    Assert.That(res, Is.EqualTo(expectedvalue));

        //}
        //[Test]

        //public void CheckSeniorOrNot([Random(20, 100, 10)] int age, [Values(false)] bool expectedvalue)
        //{
        //    var res = emp.IsSeniorCitizen(age);
        //    Assert.That(res, Is.EqualTo(expectedvalue));

        //}
        //[Test]

        //public void CheckSeniorOrNot([Random(20, 100, 10,Distinct =true)] int age, [Values(false)] bool expectedvalue)
        //{
        //    var res = emp.IsSeniorCitizen(age);
        //    Assert.That(res, Is.EqualTo(expectedvalue));

        //}

        public class TestData :IEnumerable
        {
            public IEnumerator GetEnumerator()
            {
                //yield return new TestCaseData(50).Returns(false);
                //yield return new TestCaseData(70).Returns(true);
                //yield return new TestCaseData(60).Returns(true);
                StreamReader r = new StreamReader("D:\\Unit Testing\\UnitTesting\\Day2UnitTesting\\EmployeeData.json");
                string json = r.ReadToEnd();
                List<EmployeeTestCaseData> Items = JsonConvert.DeserializeObject<List<EmployeeTestCaseData>>(json) ;
                foreach(var item in Items)
                {
                    yield return new TestCaseData(item.age).Returns(item.expectedResult);
                }
            }   
        }


    }
}
