using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gagetLab
{
    class Gadget
    {
        private string id;
        private string name;
        private double price;
        private int quantity;
        private double vat;

        public  Gadget ()
        {

        }
        public Gadget(string id, string name, double price, int quantity, double vat)
        {
            this.id = id;
            this.name = name;
            this.price = price;
            this.quantity = quantity;
            this.vat = vat;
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
        public void setQuantity(int quantity)
        {
            this.quantity = quantity;
        }
        public void setVat(double vat)
        {
            this.vat = vat;
        }
        public string getId()
        {
            return this.id;
        }
        public string getName()
        {
            return this.name;
        }
        public double getPrice()
        {
            return this.price;
        }
        public int getQuantity()
        {
            return this.quantity;
        }
        public double getVat()
        {
            return this.vat; 
        }
        
        }
    }

