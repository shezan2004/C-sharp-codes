using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace structcar
{
    struct Car
    {
        private int lid;
        private string name;
        private int cc;

        public void setLid(int lid)
        {
            this.lid = lid;
        }
        public void setName( string name)
        {
            this.name = name;
        }
        public void setCc(int cc)
        {
            this.cc = cc;
        }
        public int getLid()
        {
            return lid;
        }
        public string getName()
        {
            return name;
        }
        public int getCc()
        {
            return cc;
        }
        public void printDetails()
        {

            Console.WriteLine(" Car Id is : " + lid  );
            Console.WriteLine(" Car Name is :  " + name);
            Console.WriteLine(" Car cc : " + cc );

        }
        
    }
}
