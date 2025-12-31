using System;
using System.Collections.Generic;

namespace AcademicStaffSystem
{
    public class Staff
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public double BaseSalary { get; set; }

        public Staff(string name, string department, double baseSalary)
        {
            Name = name;
            Department = department;
            BaseSalary = baseSalary;
        }

        public virtual double CalculateSalary()
        {
            return BaseSalary;
        }
    }

    public class Lecturer : Staff
    {
        public Lecturer(string name, string department, double baseSalary)
            : base(name, department, baseSalary) { }

        public override double CalculateSalary()
        {
            return BaseSalary * 1.20;
        }
    }

    public class Administrator : Staff
    {
        public Administrator(string name, string department, double baseSalary)
            : base(name, department, baseSalary) { }

        public override double CalculateSalary()
        {
            return BaseSalary + 300;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Staff> staffMembers = new List<Staff>
            {
                new Lecturer("Lina", "CS", 1000),
                new Lecturer("Omar", "SE", 1200),
                new Administrator("Ahmad", "IT", 900),
                new Administrator("Sara", "HR", 950)
            };

            foreach (var staff in staffMembers)
            {
                PrintStaff(staff);
            }

            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        public static void PrintStaff(Staff s)
        {
            Console.WriteLine($"{s.Name} ({s.Department}) => Total Salary: {s.CalculateSalary()}");
        }
    }
}

