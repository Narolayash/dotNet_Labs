using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class OutPatientBilling : Billing
    {
        int consultationFee = 500;
        public override void CalculateBill()
        {
            Console.WriteLine("Total Bill: " + consultationFee);
        }
    }
}
