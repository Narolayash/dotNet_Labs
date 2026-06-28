using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_5
{
    internal class InvalidPaymentException : Exception
    {
        public InvalidPaymentException(string message) : base(message)
        {
        }
    }
}
