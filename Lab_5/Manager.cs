using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    internal class Manager : Employee
    {
        string Department;

        public Manager (string Name, double Salary, string Department) : base(Name, Salary)
        {
            this.Department = Department;
        }

        public override void Display()
        {
            Console.WriteLine(Name);
            Console.WriteLine(Salary);
            Console.WriteLine(Department);
        }
    }
}
