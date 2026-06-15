using System.Diagnostics;

namespace Lab_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is Lab - 2



            // Task - 1 (A)
            // Write a program to change the case of entered character.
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
            // Write a program to Replace lower case characters to upper case and Vice
            // versa.
            //Console.Write("Enter your string: ");
            //string str = Console.ReadLine();

            //foreach (char ch in str) {
            //    if (char.IsUpper(ch)) Console.Write(char.ToLower(ch));
            //    else Console.Write(char.ToUpper(ch));
            //}




            // Task - 3 (A)
            // Write a program to Replace lower case characters to upper case and Vice
            // versa.
            //Console.Write("Enter first string: ");
            //string? str1 = Console.ReadLine();

            //Console.Write("Enter second string: ");
            //string? str2 = Console.ReadLine();

            //if (str1.Contains(str2))
            //    Console.WriteLine("Yes, first string contains second string.");
            //else
            //    Console.WriteLine("NO, first string not contains second string.");



            // Task - 4 (A)
            // Find the second largest element from an array. 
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
            // Write a program to create a Simple Calculator for two numbers (Addition, 
            // Multiplication, Subtraction, Division) [using elseif ladder &Switch Case] 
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



            // Task - 6 (B)
            // Find the sum of all elements in an array.
            //Console.Write("Enter the number of elements you want: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] nums = new int[n];

            //Console.WriteLine("--- enter elements ---");
            //for (int i = 0; i < nums.Length; i++)
            //{
            //    Console.Write($"Enter {i + 1} element: ");
            //    nums[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int sum = 0;
            //foreach (int i in nums)
            //{
            //    sum += i;
            //}

            //Console.Write("Sum of all elements: " + sum);



            // Task - 7 (B)
            // Count odd and even numbers in an array.
            //Console.Write("Enter the number of elements you want: ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] nums = new int[n];

            //Console.WriteLine("--- enter elements ---");
            //for (int i = 0; i < nums.Length; i++)
            //{
            //    Console.Write($"Enter {i + 1} element: ");
            //    nums[i] = Convert.ToInt32(Console.ReadLine());
            //}

            //int oddCount = 0, evenCount = 0;
            //foreach (int i in nums)
            //{
            //    if (i % 2 == 0) evenCount++;
            //    else oddCount++;
            //}

            //Console.WriteLine("Odd numbers count: " + oddCount);
            //Console.WriteLine("Even numbers count: " + evenCount);




            // Task - 8 (B)
            Console.Write("Enter the string: ");
            string? str = Console.ReadLine();

            Console.Write("Enter the character you want to find: ");
            char ch = Console.ReadKey().KeyChar;
            Console.WriteLine();
            int firstI = str.IndexOf(ch);
            int lastI = str.LastIndexOf(ch);

            for (int i = 0; i < str.Length; i++)
            {
                if (firstI == i || lastI == i) Console.Write("D");
                else Console.Write(str[i]);
            }
        }
    }
}
