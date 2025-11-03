
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace patternLAB
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 3;
            for (int i = n; i>=1; i--)
            {
                for (int j = 1;j<=i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            for(int i =2;i<=n; i++)
            {
                for(int j =1;j<=i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();

       
            }
        }
    }
}
