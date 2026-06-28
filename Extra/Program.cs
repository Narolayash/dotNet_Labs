using System.Runtime.ExceptionServices;

namespace Extra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = {1, 2, 3, 4, 5};
            //int[] arr = { 1, 2, 3, 4, 5, 6 };

            int n = arr.Length;
            for (int i=0; i<n / 2; i++) 
            { 
                int temp = arr[i];
                arr[i] = arr[n - 1 - i];
                arr[n - 1 - i] = temp;
            }

            // print arr
            for (int i=0; i<n; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
    }
}
