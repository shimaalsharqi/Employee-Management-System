using System;
using System.Collections.Generic;

namespace project01
{
    internal class Program
    {
        class Employee
        {
            public string Name;
            public string Department;

            private int id;
            private int salary;

            // Property for Salary
            public int Salary
            {
                get { return salary; }

                set
                {
                    if (value >= 0)
                    {
                        salary = value;
                    }
                    else
                    {
                        Console.WriteLine("Salary cannot be negative");
                    }
                }
            }

            // Property for ID
            public int Id
            {
                get { return id; }

                set
                {
                    if (value > 0)
                    {
                        id = value;
                    }
                    else
                    {
                        Console.WriteLine("ID must be greater than 0");
                    }
                }
            }

            // Virtual Method
            public virtual void Work()
            {
                Console.WriteLine("Employee is working");
            }
        }

        // Developer Class
        class Developer : Employee
        {
            public string ProgrammingLanguage;

            public override void Work()
            {
                Console.WriteLine("Developer is writing code");
            }
        }

        // Designer Class
        class Designer : Employee
        {
            public string DesignTool;

            public override void Work()
            {
                Console.WriteLine("Designer is creating UI designs");
            }
        }

        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            // Developer Object
            Developer dev01 = new Developer();

            dev01.Name = "Ali";
            dev01.Department = "IT";
            dev01.Id = 1;
            dev01.Salary = 1200;
            dev01.ProgrammingLanguage = "C#";

            // Designer Object
            Designer des01 = new Designer();

            des01.Name = "Sara";
            des01.Department = "UI/UX";
            des01.Id = 2;
            des01.Salary = 1000;
            des01.DesignTool = "Figma";

            // Add to List
            employees.Add(dev01);
            employees.Add(des01);

            // Polymorphism
            foreach (Employee x in employees)
            {
                Console.WriteLine("Name: " + x.Name);
                Console.WriteLine("Department: " + x.Department);

                x.Work();

                Console.WriteLine("----------------------");
            }

            Console.ReadKey();
        }
    }
}