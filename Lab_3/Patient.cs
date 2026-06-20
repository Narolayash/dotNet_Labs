using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Lab_3
{
    internal class Patient
    {
        int Patient_ID;
        string? Name;
        int Age;
        string? Disease;
        public Patient() 
        {
            Console.Write("Patient ID: ");
            Patient_ID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Name: ");
            Name = Console.ReadLine();

            Console.Write("Age: ");
            Age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Disease: ");
            Disease = Console.ReadLine();
        }

        public void Display()
        {
            Console.WriteLine($"{Patient_ID}\t{Name}\t{Age}\t{Disease}");
        }
    }
}
