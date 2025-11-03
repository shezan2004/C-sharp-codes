using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stringMethods
{
    class Program
    {
        static void Main(string[] args)
        {
            string fullName = "touhid";
          // fullName = fullName.ToUpper();
            Console.WriteLine(fullName.ToUpper());
            Console.WriteLine(fullName);
            string phoneNumber = "123-567-8";
            phoneNumber = phoneNumber.Replace("-", "/");
            Console.WriteLine(phoneNumber);
            string insertedName = fullName.Insert(1, "hi");
            Console.WriteLine(insertedName);
            string firstName = fullName.Substring(0, 3);
            string lastName = fullName.Substring(3, 3);
            Console.WriteLine(firstName);
            Console.WriteLine(lastName);            
        }
    }
}
