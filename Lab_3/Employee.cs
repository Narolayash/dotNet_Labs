using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Employee
    {
        int Emp_ID;
        string? Name;
        string? Department;
        string? Designation;
        decimal Salary;

        public void GetEmployeeDetails()
        {
            Console.Write("Enter Employee ID: ");
            Emp_ID = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Employee Name: ");
            Name = Console.ReadLine();
            Console.Write("Enter Employee Department: ");
            Department = Console.ReadLine();
            Console.Write("Enter Employee Designation: ");
            Designation = Console.ReadLine();
            Console.Write("Enter Employee Salary: ");
            Salary = Convert.ToDecimal(Console.ReadLine());
        }

        public void DisplayEmpDetails()
        {
            Console.WriteLine($"{Emp_ID}\t{Name}\t{Department}\t{Designation}\t{Salary}");
        }
    }
}
