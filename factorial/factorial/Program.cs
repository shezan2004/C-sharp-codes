using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace factorial
{
    class Program
    {
        static void Main(string[] args)
        {
            int num;
            long fact = 1;
            Console.WriteLine(" Enter the Number : ");
            num = int.Parse(Console.ReadLine());
            for (int i = 2; i < num; i++)
            {
                fact *= i;
            }
            Console.WriteLine(" FacTorial of " + num + " : " + fact);


        }
    }
}
