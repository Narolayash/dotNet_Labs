using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }
    }

    internal class BankAccount
    {
        long AccNo;
        double Balance;

        public BankAccount (long accNo, double balance)
        {
            this.AccNo = accNo;
            this.Balance = balance;
        }

        public double getBalance ()
        {
            return this.Balance;
        }

        public void Deposite (double money)
        {
            if (money > 0)
            {
                this.Balance += money;
            }
        }

        public void WithDraw (double money)
        {
            try
            {
                if (money > this.Balance)
                {
                    throw new InsufficientBalanceException("Loal Levi chhe??");
                }

                this.Balance -= money;
            }
            catch (InsufficientBalanceException ibex)
            {
                Console.WriteLine(ibex.Message);
            }
        }
    }
}
