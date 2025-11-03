using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class M
    {
        static void Main(string[] args)
        {
            /* //default constructor
             Person p1 = new Person();
             p1.setId(1);
             p1.setName("Rahim");
             p1.setSalary(200);
             p1.printDetails();

             //parameterized constructor
             Person p2=new Person(2,"Karim",300);
             p2.printDetails();
            */

            Person[] parray = new Person[3];

             Person p3 = new Person(3, "Akarim", 400);
              Person p4 = new Person(4, "Narim", 500);
              Person p5 = new Person(5, "Nahim", 600);

              parray[0]=p3;
              parray[1] = p4;
              parray[2] = p5;

              for(int i=0;i<parray.Length;i++) 
              {
                  parray[i] =new Person();
                  Console.Write("Enter your id: ");
                  parray[i].setId(int.Parse(Console.ReadLine()));
                  Console.Write("Enter your nam: ");
                  parray[i].setName(Console.ReadLine());
                  Console.Write("Enter your salary: ");
                  parray[i].setSalary(float.Parse(Console.ReadLine()));
                  Console.WriteLine("-----------------------");
              }

              for(int i = 0; i < parray.Length; i++) 
              {
                  Console.WriteLine("User id: "+parray[i].getId());
                  Console.WriteLine("User name: "+parray[i].getName());
                  Console.WriteLine("User salary: "+parray[i].getSalary());
                  Console.WriteLine("------------------------");
              }

              
            /*
            Person p6 = new Person(int.Parse(Console.ReadLine()),Console.ReadLine(), float.Parse(Console.ReadLine()));
            p6.printDetails(); */

            int a = 1;
            string b = a.ToString();
            Console.WriteLine("asd: "+(b+1));
            float c = 123;
            string d=c.ToString();
            Console.WriteLine(d);

            DateTime dateTime = DateTime.Now;
            Console.WriteLine(dateTime);









            Console.ReadKey();
        }
    }
}
