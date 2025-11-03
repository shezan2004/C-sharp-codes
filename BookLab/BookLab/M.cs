using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLab
{
    class M
    {
        static void Main(string[] args)
        {
            Book b = new Book();
            Console.Write(" Enetr Book ID : ");
            b.setId(Console.ReadLine());

            Console.Write("Enter Book Name: ");
            b.setName(Console.ReadLine());

            Console.Write("Enter Price: ");
            double Price = double.Parse(Console.ReadLine());
            b.setPrice(Price);

            Console.Write("Enter Quantity: ");
            int Quantity = int.Parse(Console.ReadLine());
            b.setAvailableQuantity(Quantity);

            Console.WriteLine("Book Details:");
            b.showDetails();

            Console.Write("Enter quantity to add: ");
            int quantity = int.Parse(Console.ReadLine());
            b.addQuantity(quantity);

            Console.WriteLine("Updated Book Details:");
            b.showDetails();
            Console.Write("Enter discount percentage for Book b: ");
            double discountB = double.Parse(Console.ReadLine());
            b.discount(discountB);
            b.showDetails();

            Console.Write("Enter Book ID: ");
            string id = Console.ReadLine();

            Console.Write("Enter Book Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Enter Available Quantity: ");
            int availableQuantity = int.Parse(Console.ReadLine());


          
            Book c = new Book(id, name, price, availableQuantity);

            Console.WriteLine("Book Details:");
            c.showDetails();

            Console.Write("Enter quantity to add: ");
            int addQuantity = int.Parse(Console.ReadLine());
            c.addQuantity(addQuantity);

            Console.WriteLine("Updated Book Details:");
            c.showDetails();
            

            Console.Write("Enter discount percentage for Book c: ");
            double discountC = double.Parse(Console.ReadLine());
            c.discount(discountC);
            c.showDetails();



        }
    }
}
