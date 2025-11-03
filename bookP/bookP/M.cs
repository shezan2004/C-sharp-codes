using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookP
{
    class M
    {
        static void Main(string[] args)
        {
            Book a = new Book();
            a.setId("23456");
            a.setTitle("Modern Phy");
            a.setaurthorName("Boyelsted");
            a.setPrice(245.78);
            a.setQuantity(10);
            a.showDetails();
            Book b = new Book("24", "Electrric", "shezan", 2345.90, 12);
            b.showDetails();
            b.addQuantity(10);
            b.showDetails();
        }
    }
}
