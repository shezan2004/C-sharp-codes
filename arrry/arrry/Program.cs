using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arrry
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] cars = new string[4];
           
            for(int i=0; i<cars.Length; i++)
            {
                Console.Write("Enter car name : ");
                cars[i] =Console.ReadLine();
            }
            for(int i =0; i<cars.Length; i++)
            {
                Console.WriteLine( "Car Names are : " + cars[i]);
            }
        }
    }
}
