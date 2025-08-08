using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
   public class Employee
    {
        public int Age { get; set; }
        public bool IsSeniorCitizen(int age)
        {
            if(age>=60)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
