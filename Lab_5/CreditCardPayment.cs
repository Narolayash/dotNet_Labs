using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    internal class CreditCardPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            if (amount <= 0)
            {
                throw new InvalidPaymentException("Invalid payment amount.");
            }

            Console.WriteLine("Credit Card Payment Successful.");
            Console.WriteLine("Amount = " + amount);
        }
    }
}
