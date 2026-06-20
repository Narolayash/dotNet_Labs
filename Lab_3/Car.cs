using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Car
    {
        string Make;
        string Model;
        int Year;
        string FuelType;
        int Horsepower;

        public Car(string make, string model, int year, string fuelType, int horsepower)
        {
            Make = make;
            Model = model;
            Year = year;
            FuelType = fuelType;
            Horsepower = horsepower;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Make: " + Make);
            Console.WriteLine("Model: " + Model);
            Console.WriteLine("Year: " + Year);
            Console.WriteLine("Fuel Type: " + FuelType);
            Console.WriteLine("Horsepower: " + Horsepower);
        }
    }
}
