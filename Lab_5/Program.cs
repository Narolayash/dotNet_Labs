using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Lab_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task - 1
            //Console.Write("Enter the a: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Enter the b: ");
            //int s = Convert.ToInt32(Console.ReadLine());
            //int ans = 0;
            //try
            //{
            //    ans = a / s;
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //    Console.WriteLine("Mota bhia, Zero thi division no thay.");
            //}
            //Console.WriteLine("Ans: " + ans);



            // Task - 2
            //2.Write a program to accept a numeric value from the user. Use exception
            //handling to detect and handle invalid input when non - numeric data is
            //entered.
            //try
            //{
            //    Console.Write("Enter the number: ");
            //    int num = Convert.ToInt32(Console.ReadLine());
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine("Kidhu ne number enter krva no chhe!!");
            //    Console.WriteLine(ex.Message);
            //}




            // Task - 3
            //BankAccount MyAcc = new BankAccount(101010, 5000.0);
            //Console.WriteLine("Your balance: " + MyAcc.getBalance());
            //MyAcc.Deposite(1000.0);
            //Console.WriteLine("Your balance: " + MyAcc.getBalance());
            //MyAcc.WithDraw(500.0);
            //Console.WriteLine("Your balance: " + MyAcc.getBalance());
            //MyAcc.WithDraw(8000.0);
            //Console.WriteLine("Your balance: " + MyAcc.getBalance());




            // Task - 4
            //Student s1 = new Student(101, "Yash", 98);
            //Student s2 = new Student(101, "Yash", -1);




            // Task - 5
            //try
            //{
            //    Manager mg1 = new Manager("Yash", 100, "CSE");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}



            // Task - 6
            //Car c1 = new Car("4 Wheel", 300);
            //Console.WriteLine(c1.getSpeed());
            //c1.increaseSpeed();
            //Console.WriteLine(c1.getSpeed());
            //c1.increaseSpeed();
            //Console.WriteLine(c1.getSpeed());
            //c1.increaseSpeed();
            //Console.WriteLine(c1.getSpeed());
            //try
            //{
            //    c1.increaseSpeed();
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.ToString());
            //}




            // Task - 8
            try
            {
                IPayment payment;

                payment = new CreditCardPayment();
                payment.ProcessPayment(500);

                payment = new UPIPayment();
                payment.ProcessPayment(-100);
            }
            catch (InvalidPaymentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
