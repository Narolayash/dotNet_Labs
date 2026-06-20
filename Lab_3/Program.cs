namespace Lab_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task - 1
            //Faculty faculty = new Faculty();
            //faculty.GetFacultyDetails();
            //faculty.DisplayFacultyDetails();


            // Task - 2
            //Employee emp1 = new Employee();
            //emp1.GetEmployeeDetails();
            //emp1.DisplayEmployeeDetails();

            //Employee emp2 = new Employee();
            //emp1.GetEmployeeDetails();
            //emp1.DisplayEmployeeDetails();

            //Employee emp3 = new Employee();
            //emp1.GetEmployeeDetails();
            //emp1.DisplayEmployeeDetails();

            //Employee emp4 = new Employee();
            //emp1.GetEmployeeDetails();
            //emp1.DisplayEmployeeDetails();

            //Employee emp5 = new Employee();
            //emp1.GetEmployeeDetails();
            //emp1.DisplayEmployeeDetails();

            //Employee[] empList = new Employee[2];

            //for (int i = 0; i < empList.Length; i++) 
            //{
            //    empList[i] = new Employee();
            //    Console.WriteLine($"\nEmployee {i + 1}");
            //    empList[i].GetEmployeeDetails();
            //}

            //Console.WriteLine("\nID\tName\tDepartment\tDesignation\tSalary");

            //for (int i = 0; i < empList.Length; i++)
            //{
            //    empList[i].DisplayEmpDetails();
            //}




            // Task - 3
            //Cube cube1 = new Cube(10);
            //Console.WriteLine(cube1.length);
            //Console.WriteLine(cube1.volume);



            // Task - 4
            //Car car = new Car("Ferrari", "488 GTB", 2023, "Petrol", 661);
            //car.DisplayDetails();


            // Task - 5
            //Item[] items = new Item[2];

            //for (int i = 0; i < items.Length; i++)
            //{
            //    Console.WriteLine($"\nEnter Item {i + 1}");

            //    Console.Write("Item Code: ");
            //    int code = Convert.ToInt32(Console.ReadLine());

            //    Console.Write("Item Name: ");
            //    string? name = Console.ReadLine();

            //    Console.Write("Stock Quantity: ");
            //    int qty = Convert.ToInt32(Console.ReadLine());

            //    items[i] = new Item(code, name, qty);
            //}

            //Console.WriteLine();
            //Console.WriteLine("--- Inventery ---");
            //for (int i = 0; i < items.Length; i++)
            //{
            //    items[i].Display();
            //}


            // Task - 6
            Console.Write("Enter number of patients: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Patient[] p = new Patient[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nPatient {i + 1}");
                p[i] = new Patient();
            }

            for (int i = 0; i < n; i++)
            {
                p[i].Display();
            }
        }
    }
}
