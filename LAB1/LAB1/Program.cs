using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB1
{
    class Program
    {
        static void Main(string[] args)
        {
            string x = "apple";
            string y = "pie";
            float  z = 4.5f;
            char operation;

            
            Console.WriteLine("{0} , {1}, {2} ", x, y, x + y);
            Console.WriteLine("{0} , {1}, {2} ", y, x, x + y);
            Console.WriteLine("{1} , {0}, {2} ", y, x, x + y);
            Console.WriteLine("{2} , {0}, {1} ", y, x, x + y);
            Console.WriteLine("{2} , {0}, {1} ", x, y, y + x);
        }
    }
}
