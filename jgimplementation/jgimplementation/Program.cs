using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jgimplementation
{
    class Program
    {

        static void Main(string[] args)
        {
            int rows;
            Console.Write("Enter no. of rows of array: ");
            rows = int.Parse(Console.ReadLine());

            int[][] jg = new int[rows][];
            for (int i = 0; i < rows; i++)
            {
                Console.Write("Enter no of coloum in row " + (i+1) + ": ");
                int coloum = int.Parse(Console.ReadLine());
                jg[i] = new int[coloum];
                for (int j = 0; j < jg[i].Length; j++)
                {
                    Console.Write("Enter " + (j+1) +" coloum : ");
                    jg[i][j] = int.Parse(Console.ReadLine());
                }
            }

            
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < jg[i].Length; j++)
                {
                    if (jg[i][j] % 2 == 0)
                    {
                        Console.Write(jg[i][j] + " ");
                    }
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }

    }
}