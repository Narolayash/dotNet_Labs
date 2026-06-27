using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class InPatientBilling : Billing
    {
        int days = 5;
        double roomCharge = 2000;
        public override void CalculateBill()
        {
            Console.WriteLine("Total Bill: " + (days * roomCharge));
        }
    }
}
