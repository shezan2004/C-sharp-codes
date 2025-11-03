
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sumOddEven
{
    class Program
    {
        static void Main(string[] args)
        {
            int sumOdd = 0;
            int sumEven = 0;

            for(int i = 0;i<=100; i++)
            {
                if(i%2== 0)
                {
                    sumEven += i;
                }
                else
                {
                    sumOdd += i;
                }
                
            }
            Console.WriteLine( " Summation Of Odd numbers : " +sumOdd);
            Console.WriteLine(" Summation of Even Numbers : " +sumEven);
        }
    }
}
