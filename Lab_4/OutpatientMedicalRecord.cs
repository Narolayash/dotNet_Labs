using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class OutpatientMedicalRecord : PatientRecord
    {
        public override void CompileReport()
        {
            Console.WriteLine("Outpatient Medical Report Compiled.");
        }
    }
}
