using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace returnn
{
    class Program
    {
        static void Main(string[] args)
        {
            double x;
            double y;
            double result;
            Console.Write(" x = ");
            x = Convert.ToDouble(Console.ReadLine());
            Console.Write(" y = ");
            y = Convert.ToDouble(Console.ReadLine());
            result = multiply(x, y);
            Console.WriteLine(result);

        }
        static double multiply(double x , double y)
        {
            double z = x * y;
            return z;
        }
    }
}
