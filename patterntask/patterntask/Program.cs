using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace patterntask
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int k = n - i; k > 0; k--)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= i; j++)
                {
                    
                        Console.Write("* ");
                    
                }
                Console.WriteLine();
            }
            for (int i = n - 1; i > 0; i--)
            {
                for (int k = n - i ; k > 0 ; k--)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= i; j++)
                {
                    {
                        Console.Write("* ");
                    }
                }
                Console.WriteLine();

            }

        }
    }
}
