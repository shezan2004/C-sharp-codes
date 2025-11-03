using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegates
{
    class GFG
    {
        public delegate int cal(int m, int n);
        public delegate void mdelegte(string msg);

        public static int plus(int c, int d)
        {
            return c + d;
        }

        public static int minus(int c, int d)
        {
            return c - d;
        }

        public static void calculator2(int m, int n, cal x1)
        {
            int z = x1(m, n);
            Console.WriteLine("Result: " + z);
        }

        public static void DisplayPlayer(string name)
        {
            Console.WriteLine("Player " + name);
        }

        public static void DisplayCricketer(string name)
        {
            Console.WriteLine("Cricketer " + name);
        }
    }

    class Employee<X>
    {
        public void ShowDetails(X data)
        {
            Console.WriteLine("The provided data is: " + data);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Choose operation (1 = Add, 2 = Subtract): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                GFG.calculator2(a, b, GFG.plus);
            }
            else if (choice == 2)
            {
                GFG.calculator2(a, b, GFG.minus);
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.Write("Enter a football player's name: ");
            string playerName = Console.ReadLine();

            Console.Write("Enter a cricketer's name: ");
            string cricketerName = Console.ReadLine();

            GFG.mdelegte d = GFG.DisplayPlayer;
            d(playerName);

            GFG.mdelegte d1 = GFG.DisplayCricketer;
            d1(cricketerName);

            Console.Write("Enter employee name: ");
            string eName = Console.ReadLine();

            Console.Write("Enter employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Employee<string> nameDetails = new Employee<string>();
            nameDetails.ShowDetails(eName);

            Employee<int> idDetails = new Employee<int>();
            idDetails.ShowDetails(id);

            Console.Write("Enter a value for a (nullable int): ");
            int p = Convert.ToInt32(Console.ReadLine());
            int? nullableA = p;

            Console.Write("Enter a value for b (nullable int, press Enter to leave empty): ");
            string bInput = Console.ReadLine();

            int? nullableB = null;
            if (!string.IsNullOrWhiteSpace(bInput))
            {
                nullableB = Convert.ToInt32(bInput);
            }

            Console.WriteLine("Value of a: " + nullableA);

            if (nullableB.HasValue)
            {
                Console.WriteLine("Value of b: " + nullableB.Value);
            }
            else
            {
                Console.WriteLine("b is null");
            }
        }
    }
}

