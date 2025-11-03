using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace typeCasting.cs
{
    class Program
    {
        static void Main(string[] args)
        {
            double a = 3.1416d;
            int b = Convert.ToInt32(a);
            Console.WriteLine(b);
            Console.WriteLine(b.GetType());
            int c = 123;
            double d = Convert.ToDouble(c) + 0.1;
            Console.WriteLine(d);
            Console.WriteLine(d.GetType());
            string f = Convert.ToString(c);
            Console.WriteLine(c);
            string g = "$";
            char h = Convert.ToChar(g);
            Console.WriteLine(h);
            Console.WriteLine(h.GetType());
        }
    }
}
