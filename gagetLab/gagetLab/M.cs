using gadgetLab;
using gagetLab;
using System;

namespace gadgetLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Gadget[] gadgets = new Gadget[5];
            gadgets[0] = new Gadget("1", "Smartphone", 50000.9, 10, 10);
            gadgets[1] = new Gadget("2", "Laptop", 10000.3, 5, 15);
            gadgets[2] = new Gadget("3", "Tablet", 3000.9, 8, 8);
            gadgets[3] = new Gadget("4", "Smartwatch", 1500.5, 20, 12);
            gadgets[4] = new Gadget("5", "Camera", 75000, 3, 18);

            double totalPrice = 0;
            Console.WriteLine("Products are:\n");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine((i + 1) + ". " + gadgets[i].getName() + " - Price: " + gadgets[i].getPrice() + " - Stock: " + gadgets[i].getQuantity() + " - VAT: " + gadgets[i].getVat() + "%");
            }

            while (true)
            {
                Console.Write("\nEnter gadget number to buy (0 to exit): ");
                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 0)
                {
                    break;
                }

                if (choice < 1 || choice > 5)
                {
                    Console.WriteLine("Please choose a number between 1 and 5.");
                    continue;
                }

                Gadget selected = gadgets[choice - 1];

                Console.Write("How many " + selected.getName() + " do you want to buy? ");
                int Quantity = Convert.ToInt32(Console.ReadLine());

                if (Quantity > selected.getQuantity())
                {
                    Console.WriteLine("Sorry, not enough in stock.");
                    continue;
                }

                double price = selected.getPrice() * Quantity;
                double vat = (price * selected.getVat()) / 100;
                double vatPrice = price + vat;
                Console.WriteLine("Bought " + Quantity + " " + selected.getName() + " for " + vatPrice + " (with VAT).");
                totalPrice += vatPrice;
            }
            Console.WriteLine("\n Total bill: " + totalPrice);
        }
    }
}
