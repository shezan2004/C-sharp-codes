using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Manager: Person
    {
        private int yearsOE;

        Manager(int id, string name, float salary,int yearsOE): base(id,name,salary)
        {
           // base.id = id;
        }

        public void setYearsOE(int yearsOE)
        { this.yearsOE = yearsOE; }

        public int getYearsOE() {  return yearsOE; }
    }
}
