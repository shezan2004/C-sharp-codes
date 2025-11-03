using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace userInput.cs
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write(" What is your name : ");
           string c = Console.ReadLine();
            Console.Write(" What is your age : ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Hello " + c);
            Console.WriteLine(" Your age is : " +age);

        }
    }
}
