using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    internal interface ITransaction
    {
        public void Deposit(double amount);
        public void WithDrawal(double amount);  
    }
}
