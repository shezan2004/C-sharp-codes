using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookLab
{
    class Book
    {
        private string id;
        private string name;
        private double price;
        private int availableQuantity;

        public  Book()
        {

        }
        public Book(string id, string name, double price, int availableQuantity )
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.availableQuantity = availableQuantity;
        }
        public void setId(string id)
        {
            this.id = id;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setPrice(double price)
        {
            this.price = price;
        }
        public void setAvailableQuantity(int availableQuantity)
        {
            this.availableQuantity = availableQuantity;
        }
        public string getId()
        {
            return this.id;
        }
        public string getName()
        {
            return this.name;
        }
        public double getPrice(double price)
        {
            return this.price;
        }
        public int getAvailableQuantity()
        {
            
                return this.availableQuantity;
            
        }
        public void addQuantity(int quantity)
        {
            if (quantity > 0)
            {
                this.availableQuantity += quantity;
            }
            else
            {
                Console.WriteLine(" Please add a positive number ");
            }
        }
        public void discount(double percentage)
        {
            if (percentage > 0 && percentage <= 100)
            {
                double discountAmount = (this.price * percentage) / 100;
                this.price -= discountAmount;
                Console.WriteLine("Discount applied successfully!");
            }
            else
            {
                Console.WriteLine("Invalid discount percentage. Must be between 0 and 100.");
            }
        }

        public void showDetails()
        {
            Console.WriteLine("Book Id : "+ this.id);
            Console.WriteLine("Book Book : " + this.name);
            Console.WriteLine("Book Price : " + this.price);
            Console.WriteLine("Book available Quantity : "+ this.availableQuantity);

        }
    }
}
