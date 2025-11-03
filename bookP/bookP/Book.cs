using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookP
{
    class Book
    {
        private string id;
        private string title;
        private string aurthorName;
        private double price;
        private int quantity;

        public Book()
        {
            Console.WriteLine(" DEFAULT object");
        }

        public  Book(string id, string title, string aurthorName, double price,int quantity)
        {
            this.id = id;
            this.title = title;
            this.aurthorName = aurthorName;
            this.price = price;
            this.quantity = quantity;

        }
        public void setId(string id)
        {
            this.id = id;
        }
        public void setTitle(string title) 
        { 
            this.title = title; 
        }
        public void setaurthorName(string aurthorName)
        {
            this.aurthorName=aurthorName;
        }
        public void setPrice(double price)
        {
            this.price = price;
        }
        public void setQuantity(int quantity)
        {
            this.quantity = quantity;
        }
        public string getId()
        {
            return this.id;
        }

        public string getTitle()
        {
            return this.title;
        }
        public string getAurthorName()
        {
            return this.aurthorName;
        }
        public double getPrice()

        {
            return this.price;
        }        
        public int getQuantity()
        {
            return this.quantity;
        }
        public void showDetails()
        {
            Console.WriteLine(" Parameter wise");
            Console.WriteLine(" .........................");
            Console.WriteLine(" Book id   : " + this.id);
            Console.WriteLine(" Book Title: " + this.title);
            Console.WriteLine(" Aurthor Name: "+ this.aurthorName);
            Console.WriteLine(" Price : " + this.price);
            Console.WriteLine(" Quantity : " + this.quantity);
        }
        public void addQuantity(int ammount)
        {
            if (ammount > 0)
            {
                this.quantity += ammount;
            }
            else
            {
                Console.WriteLine(" Enter positive number ");

            }
        }
    }
}
