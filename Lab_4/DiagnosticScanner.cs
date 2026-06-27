using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class DiagnosticScanner : MedicalEquipment
    {
        double calibrationAllowance;

        public DiagnosticScanner(double fee, double calibrationAllowance) : base(fee)
        {
            this.calibrationAllowance = calibrationAllowance;
        }

        public void CalculateMaintenanceCost()
        {
            Console.WriteLine("Maintenance Cost = " + (serviceFee + calibrationAllowance));
        }
    }
}
