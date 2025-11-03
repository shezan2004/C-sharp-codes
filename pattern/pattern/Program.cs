using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pattern
{
    class Program
    {
        static void Main(string[] args)
        {
           for (int i = 0; i<3; i++)
            {
                for (int j = 1;j <=4; j++)
                {
                    Console.Write((i + j ) + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
