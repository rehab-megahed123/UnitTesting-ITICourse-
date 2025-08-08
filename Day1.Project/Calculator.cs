using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1.Project
{
    public class Calculator
    {
        public int Add_int(int x, int y)
        {
            return x + y;
        }
        public int Sub_int(int x, int y)
        {
            return x - y;
        }
        public int Div_int(int x, int y)
        {
            return x / y;
        }
        public double Div_Double(double x, double y)
        {
            if (y == 0)
            {
                throw new DivideByZeroException();
                //return 0.5;
            }
            else
            {
                return x / y;
            }
        }
    }
}
