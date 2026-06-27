namespace Lab_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task - 1
            //Console.Write("Enter Doctor Name: ");
            //string? name = Console.ReadLine();

            //Console.Write("Enter Basic Pay: ");
            //double basicPay = Convert.ToDouble(Console.ReadLine());

            //Console.Write("Enter Doctor Allowance: ");
            //double allowance = Convert.ToDouble(Console.ReadLine());

            //Doctor d = new Doctor(name, basicPay, allowance);

            //Console.WriteLine("\n--- Doctor Details ---");
            //d.Display();

            //Staff st = new Staff("Yash", 500);
            //st.Display();



            // Task - 2
            //InPatientBilling p1 = new InPatientBilling();
            //p1.CalculateBill();

            //OutPatientBilling p2 = new OutPatientBilling();
            //p2.CalculateBill();



            // Task - 3
            //EmailNotification email = new EmailNotification();
            //email.SendNotification("Hello");

            //SMSNotification sms = new SMSNotification();
            //sms.SendNotification("Hello");


            // Task - 4
            //DiagnosticScanner ds = new DiagnosticScanner(5000, 1500);
            //ds.CalculateMaintenanceCost();



            // Task - 5
            //PatientRecord p1 = new InpatientMedicalRecord();
            //PatientRecord p2 = new OutpatientMedicalRecord();

            //p1.CompileReport();
            //p2.CompileReport();




            // Task - 6
            IInventoryManager grocery = new GroceryStock();
            IInventoryManager electronic = new ElectronicStock();

            try
            {
                grocery.CheckStock("Rice", 30);
                electronic.CheckStock("Laptop", 25);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
