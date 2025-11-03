using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jaggedArry
{
    class Program
    {
        static void Main(string[] args)
        {
            //int[][] jg = new int[4][];
            //jg[0] = new int[] { 1, 2, 4,5 };
            //jg[1] = new int[] { 3, 4 , 9};
            //jg[2] = new int[] { 1 ,2};
            //jg[3] = new int[] { 0 };
            //for( int i = 0; i<jg.Length; i++)
            //{
            //    for(int j = 0; j< jg[i].Length; j++)
            //    {
            //        Console.Write(jg[i][j] + " ");
            //    }
            //    Console.WriteLine();

            Console.Write(" How many rows you want to take : ");
            int rows = int.Parse(Console.ReadLine());

            int[][] jg = new int[rows][];
            for (int i = 0; i < jg.Length; i++)
            {
                Console.Write(" how many coloums you want to take  for "+ (i+1)+ " row: ");
                int coloum = int.Parse(Console.ReadLine());
                jg[i] = new int[coloum];
                for (int j = 0; j < jg[i].Length; j++)
                {
                    Console.Write(" Enter Coloum " + (j + 1) + ": ");
                    jg[i][j] = int.Parse(Console.ReadLine());
                }
            }
            for (int i = 0; i < jg.Length; i++)
            {
                for (int j = 0; j < jg[i].Length; j++)
                {
                    Console.Write(jg[i][j] + " ");
                }
                Console.WriteLine();

            }
        }
    }
}

