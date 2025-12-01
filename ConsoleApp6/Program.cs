using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRecord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student();

            student1.Name = "Mohamad";
            student1.Id = 111;
            student1.Gpa = 3.5;
            student1.DisplayRecord();

            student2.Name = "Adham";
            student2.Id = 222;
            student2.Gpa = -1;
            student2.DisplayRecord();
        }
    }

    public class Student
    {
        private String name;
        private int id;
        private double gpa;

        public String Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public double Gpa
        {
            get { return this.gpa; }
            set
            {
                if (value < 0 || value > 4)
                {
                    Console.WriteLine(" Invalid GPA ");
                    gpa = 0;
                }
                else
                {

                    gpa = value;
                }
            }
        }

        public void DisplayRecord()
        {
            Console.WriteLine("\n");
            Console.WriteLine($" Student name : {name} ");
            Console.WriteLine($" Student ID : {id} ");
            Console.WriteLine($" Student GPA : {gpa}");
            Console.WriteLine("\n");
        }
    }
}