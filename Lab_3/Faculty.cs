using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Faculty
    {
        int Id;
        string? Name;
        int Age;
        float Weigth;
        float Heigth;

        public void GetFacultyDetails()
        {
            Console.Write("Enter your id: ");
            Id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter your name: ");
            Name = Console.ReadLine();
            Console.Write("Enter your age: ");
            Age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter your weight: ");
            Weigth = Convert.ToSingle(Console.ReadLine()); 
            Console.Write("Enter your height: ");
            Heigth = Convert.ToSingle(Console.ReadLine());
        }

        public void DisplayFacultyDetails()
        {
            Console.WriteLine("Id: " + Id);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Weight: " + Weigth);
            Console.WriteLine("Height: " + Heigth);
        }
    }
}
