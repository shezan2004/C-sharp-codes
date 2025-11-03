using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace math.cs
{
    class Program
    {
        static void Main(string[] args)
        {
            //double x = 3;
            //double y = 5;

            //double a = Math.Pow(x, 2);
            //double b = Math.Sqrt(x);
            //double c = Math.Abs(x);
            //double d = Math.Round(x);
            //double e = Math.Ceiling(x);
            //double f = Math.Floor(x);
            //double g = Math.Max(x, y);
            //double h = Math.Min(x, y);

            //Console.WriteLine(a);
            int x, y;
            Console.Write(" First : ");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write(" Second : ");
            y = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" Third : ");
           int  z = Convert.ToInt32(Console.ReadLine());
            // Console.WriteLine("{0} , {1} , {2}  = {3} " , x, y, z, z+ x + y);
            Console.WriteLine("{0} , {1} , {2}  = {3} ,{4} ", x, y, z, z + x + y,x-y);

            Console.ReadKey();

        }
    }
}
