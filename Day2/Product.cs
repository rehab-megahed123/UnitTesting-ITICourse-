using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Day2.ProductClass;

namespace Day2
{
   public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ReturnProductClassBasedOnPrice(int price)
        {
            if (price > 1000)
            {
                return ProductClassEnum.FirstClass.ToString();
            }
            else
            {
                return ProductClassEnum.SecondClass.ToString();
            }
        }
    }
}
