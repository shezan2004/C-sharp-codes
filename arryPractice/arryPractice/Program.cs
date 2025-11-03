using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arryPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] students = new string[5];
            
            for (int i = 0; i < 5; i++)
            {
                Console.Write((i+1) +" Student Name : ");
                students[i] = Console.ReadLine();

            }
            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine(i + 1 + " Student Name : " + students[i]);
            }
            foreach (string s in students)
            {
                Console.WriteLine(s);

            }
            foreach (var y in students)
            {
                Console.WriteLine(y);
            }
            int[][] jg = new int[4][];
            jg[0] = new int[] { 1, 2, 4, 5 };
            jg[1] = new int[] { 5, 6, 7 };
            jg[2] = new int[] { 3, 4 };
            jg[3] = new int[] { 1 };
            for (int i = 0; i < jg.Length; i++)
            {
                for (int j = 0; j < jg[i].Length; j++)
                {
                    Console.Write(jg[i][j] + " ");
                }
            }
        }
    }
}


    //class Program
    //        {
    //            static void Main()
    //            {
    //                // Define two arrays
    //                int[] a = new int[] { 1, 2, 3, 4 };
    //                int[] b = new int[] { 1, 2, 3, 4 };

//                // Create a new array to store merged values
//                int[] c = new int[a.Length + b.Length];

//                // Copy elements from 'a' to 'c'
//                for (int i = 0; i < a.Length; i++)
//                {
//                    c[i] = a[i];
//                }

//                // Copy elements from 'b' to 'c' after 'a' elements
//                for (int i = 0; i < b.Length; i++)
//                {
//                    c[a.Length + i] = b[i];  // Corrected indexing
//                }

//                // Print merged array
//                Console.Write("Merged Array: ");
//                for (int i = 0; i < c.Length; i++)
//                {
//                    Console.Write(c[i] + " ");
//                }

//                Console.WriteLine(); // Move to the next line
//            }
//        }





