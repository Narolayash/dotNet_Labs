using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    public class InsufficientBalance : Exception
    {
        public InsufficientBalance(string message) : base(message) { }
    }


    internal class MiniBank : ITransaction
    {
        double amount;

        public MiniBank(double amount)
        {
            this.amount = amount;
        }

        public double GetAmount () { return  amount; }

        public void Deposit(double amount)
        {
            this.amount += amount;
        }

        public void WithDrawal(double amount)
        {
            try
            {
                if (this.amount < amount)
                {
                    throw new InsufficientBalance("Paisa nahi hai!");
                }

                this.amount -= amount;
            }
            catch (Exception ex)
            {
                throw new InsufficientBalance(ex.Message);
            }
        }
    }
}
