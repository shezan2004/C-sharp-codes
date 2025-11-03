using associationLabTask.BookStoreApp;
using System;

namespace associationLabTask
{
    internal class M
    {
        static void Main(string[] args)
        {
            Book book1 = new Book();
            Console.WriteLine("Enter details for Book 1:");

            Console.Write("Book ID: ");
            book1.SetBookId(Convert.ToInt32(Console.ReadLine()));


            Console.Write("Book Name: ");
            book1.SetBookName(Console.ReadLine());

            Console.Write("Author Name: ");
            book1.SetAurthorName(Console.ReadLine());

            Console.Write("Price: ");
            book1.SetPrice(Convert.ToDouble(Console.ReadLine()));

            Console.Write("Quantity: ");
            book1.SetQuantity(Convert.ToInt32(Console.ReadLine()));

            Console.WriteLine("\n--- Book 1 Initial Details ---");
            book1.ShowBookInfo();

            Console.WriteLine("\nEnter details for Book 2:");

            Console.Write("Book ID: ");
            int id2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Book Name: ");
            string name2 = Console.ReadLine();

            Console.Write("Author Name: ");
            string author2 = Console.ReadLine();

            Console.Write("Price: ");
            double price2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Quantity: ");
            int qty2 = Convert.ToInt32(Console.ReadLine());

            Book book2 = new Book(id2, name2, author2, price2, qty2);

            Console.WriteLine("\n Book 2 Initial Details ---");
            book2.ShowBookInfo();

            Console.Write("\nAdd quantity to Book 1: ");
            int add1 = Convert.ToInt32(Console.ReadLine());
            book1.AddQuantity(add1);

            Console.Write("Sell quantity from Book 1: ");
            int sell1 = Convert.ToInt32(Console.ReadLine());
            book1.SellQuantity(sell1);

            Console.Write("\nAdd quantity to Book 2: ");
            int add2 = Convert.ToInt32(Console.ReadLine());
            book2.AddQuantity(add2);

            Console.Write("Sell quantity from Book 2: ");
            int sell2 = Convert.ToInt32(Console.ReadLine());
            book2.SellQuantity(sell2);

            Console.WriteLine("\n--- Book 1 After Add/Sell ---");
            book1.ShowBookInfo();

            Console.WriteLine(" Book 2 After Add/Sell ");
            book2.ShowBookInfo();

            Console.WriteLine("\nEnter BookShop details for Book 1:");
            Console.Write("Category: ");
            string category1 = Console.ReadLine();
            Console.Write("Publisher: ");
            string publisher1 = Console.ReadLine();
            BookShop shop1 = new BookShop(category1, publisher1, book1);

            Console.WriteLine("\nEnter BookShop details for Book 2:");
            Console.Write("Category: ");
            string category2 = Console.ReadLine();
            Console.Write("Publisher: ");
            string publisher2 = Console.ReadLine();
            BookShop shop2 = new BookShop(category2, publisher2, book2);

            Console.WriteLine("\n BookShop 1 Details ");
            shop1.ShowShopInfo();

            Console.WriteLine("\n BookShop 2 Final Details ");
            shop2.ShowShopInfo();

            Console.ReadKey();
        }
    }
}
 
