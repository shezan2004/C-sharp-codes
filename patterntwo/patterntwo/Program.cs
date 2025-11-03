using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace patterntwo
{
    class Program
    {
        static void Main(string[] args)
        {
            int row = 3;
            int col = 4;
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if ((i + j) % 2 == 0)
                    {
                        Console.Write("X" + " ");
                    }
                    else
                    {
                        Console.Write("O" + " ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
            
        
    

