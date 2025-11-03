using associationLabTask.BookStoreApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace associationLabTask
{
    internal class BookShop
    {
        private string category;
        private string publisher;
        private Book book;


        public BookShop() { }


        public BookShop(string category, string publisher, Book book)
        {
            this.category = category;
            this.publisher = publisher;
            this.book = book;
        }


        public void SetCategory(string category)
        {
            this.category = category;
        }
        public void SetPublisher(string publisher)
        {
            this.publisher = publisher;
        }
        public void SetBook(Book book)
        {
            this.book = book;
        }


        public void ShowShopInfo()
        {
            Console.WriteLine("Information for book 2 :");
            Console.WriteLine($"Category: {category}");
            Console.WriteLine($"Publisher: {publisher}");
            if (book != null)
            {
                book.ShowBookInfo();
            }
        }
    }
}
