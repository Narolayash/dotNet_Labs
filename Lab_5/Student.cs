using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    public class InvalidMarks : Exception
    {
        public InvalidMarks(string message) : base(message) { }
    }
    internal class Student
    {
        int RollNo;
        string? Name;
        int Marks;

        public int getMarks() { return Marks; }

        public Student(int rollNo, string? name, int marks)
        {
            try
            {
                RollNo = rollNo;
                Name = name;
                if (marks < 0 || marks > 100)
                {
                    throw new InvalidMarks("Pedhi uthi jase.");
                }
                Marks = marks;
            }
            catch (Exception e) 
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
