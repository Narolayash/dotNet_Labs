using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class InpatientMedicalRecord : PatientRecord
    {
        public override void CompileReport()
        {
            Console.WriteLine("Inpatient Medical Report Compiled.");
        }
    }
}
