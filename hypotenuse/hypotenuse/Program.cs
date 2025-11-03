using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hypotenuse
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write(" A : ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write(" B : ");
            double b = Convert.ToDouble(Console.ReadLine());
            double c = Math.Sqrt((a * a) + (b * b));
            Console.WriteLine("Hypotenuse : " + c);
        }
    }
}
