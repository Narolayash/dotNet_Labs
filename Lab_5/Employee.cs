using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    public class NegativeSalaryException : Exception
    {
        public NegativeSalaryException(string message) : base(message) { }
    }
    internal class Employee
    {
        protected string? Name;
        protected double Salary;

        public Employee(string? Name, double Salary)
        {
            if (Salary < 0)
            {
                throw new NegativeSalaryException("Salary can not be negative.");
            }

            this.Name = Name;
            this.Salary = Salary;
        }

        public virtual void Display()
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Salary: " + Salary);  
        }
    }
}
