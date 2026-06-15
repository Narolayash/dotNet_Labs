namespace Lab_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is Lab - 2



            // Task - 1 (A)
            //Console.Write("Enter character: ");
            //char ch = Console.ReadKey().KeyChar;

            //Console.WriteLine("\nYou enter -> " + ch);

            //if (char.IsUpper(ch)) ch = char.ToLower(ch);
            //else if (char.IsLower(ch)) ch =char.ToUpper(ch);
            //else { 
            //    Console.WriteLine("enter valid character."); 
            //    return;
            //}

            //Console.WriteLine("after change -> " + ch);




            // Task - 2 (A)
            //Console.Write("Enter your string: ");
            //string str = Console.ReadLine();

            //foreach (char ch in str) {
            //    if (char.IsUpper(ch)) Console.Write(char.ToLower(ch));
            //    else Console.Write(char.ToUpper(ch));
            //}




            // Task - 3 (A)
            //Console.Write("Enter first string: ");
            //string? str1 = Console.ReadLine();

            //Console.Write("Enter second string: ");
            //string? str2 = Console.ReadLine();

            //if (str1.Contains(str2))
            //    Console.WriteLine("Yes, first string contains second string.");
            //else
            //    Console.WriteLine("NO, first string not contains second string.");



            // Task - 4 (A)
            //Console.Write("Enter the number of elements you want: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] nums = new int[n];

            //Console.WriteLine("--- enter elements ---");
            //for (int i = 0; i< nums.Length; i++)
            //{
            //    Console.Write($"Enter {i+1} element: ");
            //    nums[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int largest = int.MinValue;
            //int secondLarget = int.MinValue;

            //for (int i = 0;i< nums.Length;i++)
            //{
            //    if (nums[i]>largest)
            //    {
            //        secondLarget = largest;
            //        largest = nums[i];
            //    }
            //    else if (nums[i] > secondLarget && nums[i] != largest)
            //    {
            //        secondLarget = nums[i];
            //    }
            //}

            //Console.WriteLine("Second largest element in give array is: " + secondLarget);



            // Task - 5 (A)
            //Console.WriteLine("--- Enter expression ---");
            //Console.Write("Enter first operand: ");
            //float o1 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Enter operation: ");
            //char op = Console.ReadKey().KeyChar;
            //Console.WriteLine(2);
            //Console.Write("Enter second operand: ");
            //float o2 = Convert.ToInt32(Console.ReadLine());

            //float ans = 0;
            //if (op == '+') ans = o1 + o2;
            //else if (op == '-') ans = o1 - o2;
            //else if (op ==  '*') ans = o1 * o2;
            //else if (op ==  '/' && o2 != 0) ans = o1 / o2;
            //else
            //{
            //    Console.WriteLine("Wrong operaion");
            //    return;
            //}

            //Console.WriteLine($"{o1} {op} {o2} = {ans}");



            // Task - 5 (B)
            Console.Write("Enter the number of elements you want: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] nums = new int[n];

            Console.WriteLine("--- enter elements ---");
            for (int i = 0; i < nums.Length; i++)
            {
                Console.Write($"Enter {i + 1} element: ");
                nums[i] = Convert.ToInt32(Console.ReadLine());
            }

            int sum = 0;
            foreach (int i in nums)
            {
                sum += i;
            }

            Console.Write("Sum of all elements: " + sum);




        }
    }
}
