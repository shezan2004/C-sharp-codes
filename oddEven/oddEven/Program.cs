using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oddEven
{
    class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.Write(" Enter Number : ");
            num = int.Parse(Console.ReadLine());
            if( num%2 == 0)
            {
                Console.WriteLine(num + " is a Even number : ");
            }
            else
            {
                Console.WriteLine(num + " is a odd number : ");
            }
        }
    }
}
