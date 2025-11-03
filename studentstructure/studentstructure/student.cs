using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace studentstructure
{
    class student
    {
        private int id;
        private string name;
        private double cgpa;

        public void setId(int id)
        {
            this.id = id;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setCgpa(double cgpa)
        {
           this.cgpa = cgpa;
        }
        public int getId()
        {
            return this.id;
        }
        public string getName()
        {
            return this.name;
        }
        public double getCgpa()
        {
            return cgpa;
        }
        public void printDetails()
        {
            Console.WriteLine(" Student ID : " + id);
            Console.WriteLine(" Student Name : " + name);
            Console.WriteLine(" CGPA : " + cgpa);
        }
       static void Main(string[] args)
        {
            student student1 = new student();
            student1.id = 23;
            student1.name = " Shezan";
            student1.cgpa = 3.00;

            student student2 = new student();
            student2.id = 28;
            student2.name = "kaif";
            student2.cgpa = 2.50;

            student1.printDetails();
            student2.printDetails(); ;
        }
    }
}
