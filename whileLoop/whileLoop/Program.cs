using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace whileLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write(" Enter your Name : ");
           string name = Console.ReadLine();
            while(name == "")
            {
                Console.WriteLine(" Please Enter Your Name : ");
                name = Console.ReadLine();
            }
            Console.WriteLine(" Hello " + name);
        }
    }
}
