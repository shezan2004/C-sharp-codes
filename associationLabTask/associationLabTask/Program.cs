using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace associationLabTask
{
    using System;

    namespace BookStoreApp
    {
        public class Book
        {
            private int bookId;
            private string bookName;
            public string aurthorName;
            private double price;
            private int quantity;

            public int V1 { get; }
            public string V2 { get; }
            public int V3 { get; }
            public int V4 { get; }

            public Book() { }

            public Book(int bookId, string bookName, string aurthorName, double price, int quantity)
            {
                this.bookId = bookId;
                this.bookName = bookName;
                this.aurthorName = aurthorName;
                this.price = price;
                this.quantity = quantity;
            }

            public void SetBookId(int bookId)
            {
                this.bookId = bookId;
            }
            public void SetBookName(string bookName)
            {
                this.bookName = bookName;
            }
            public void SetAurthorName(string aurthorName)
            {
                this.aurthorName= aurthorName;
            }
            public void SetPrice(double price)
            {
                this.price = price;
            }
            public void SetQuantity(int quantity)
            {
                this.quantity = quantity;
            }


            public int GetBookId()
            {
                return bookId;
            }
            public string GetBookName()
            {
                return bookName;
            }
            public string GetAurthorName()
            {
                return aurthorName;
            }
            public double GetPrice()
            {
                return price;
            }
            public int GetQuantity()
            {
                return quantity;
            }


            public void AddQuantity(int amount)
            {
                if (amount > 0)
                    quantity += amount;
            }

            public void SellQuantity(int amount)
            {
                if (amount > 0 && amount <= quantity)
                    quantity -= amount;
            }


            public void ShowBookInfo()
            {
                Console.WriteLine("Book ID: " + this.bookId );
                Console.WriteLine("Book Name: " + this.bookName);
                Console.WriteLine(" Aurthor Name: " + this.aurthorName);
                Console.WriteLine("Price: " + this.price);
                Console.WriteLine( "Quantity:" + this.quantity);
            }
        }
       
    }
}
