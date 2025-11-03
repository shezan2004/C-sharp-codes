using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace method
{
    class Program
    {
        static void Main(string[] args)
        {
            int age = 10;
            String name = "Shezan";
          
            string fatherName;
            fatherName =Console.ReadLine();
            printt(name, age, fatherName);

        }
        static void printt(string name,  int age , string fatherName)
        {
            Console.WriteLine("Your name is " + name);
            Console.WriteLine(" Your age : " + age);
            Console.WriteLine(" Your Father Name Is "+ fatherName);
        }
    }
}
