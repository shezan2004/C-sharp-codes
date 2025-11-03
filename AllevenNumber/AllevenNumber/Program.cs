using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllevenNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.Write(" Enter Number : ");
            num = int.Parse(Console.ReadLine());
            for (int i = 0; i < num; i++)
            {
                Console.Write(i + " ");
            }

        }
    }
}
