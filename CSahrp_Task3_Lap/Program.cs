using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharp_Task_Lap5
{
    internal class Program
    {
        //Task_3
        static (int sum, int sub) Calculate(int a, int b, int c, int d)
        {
            int sum = a + b;
            int sub = c - d;
            return (sum, sub);
        }

        //Task_4
        static int SumOfDigits(int num)
        {
            int sum = 0;
            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            return sum;
        }
        //Task_5
        static bool IsPrime(int num)
        {
            if (num <= 1)
                return false;
            for (int i = 2; i < Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        //Task_6
        static void MinMaxArray(int[] arr, out int min, out int max)
        {
            min = arr[0];
            max = arr[0];

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
                if (arr[i] > max)
                {
                    max = arr[i];
                }
            }
        }
        //Task_7
        static long Factorial(int num)
        {
            long result = 1;
            for (int i = 1; i <= num; i++)
            {
                result *= i;
            }
            return result;
        }
        //Task_8
        static string ChangeChar(string str, int index, char newChar)
        {
            char[] chars = str.ToCharArray();
            chars[index] = newChar;
            return new string(chars);
        }
        //Task_9
        static int SecondLargest(int[] arr)
        {
            int largest = int.MinValue;
            int second = int.MinValue;

            foreach (int num in arr)
            {
                if (num > largest)
                {
                    second = largest;
                    largest = num;
                }
                else if (num > second && num != largest)
                {
                    second = num;
                }
            }

            return second;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Calculate(2, 4, 10, 5));
            Console.WriteLine("-------------------");
            Console.WriteLine("Enter a Number : ");
            int.TryParse(Console.ReadLine(), out int num);
            Console.WriteLine($"The sum of the digits of the number {num} is: {SumOfDigits(num)}");
            Console.WriteLine("-------------------");
            Console.WriteLine(IsPrime(5));
            Console.WriteLine("-------------------");
            int[] arr = { 5, 2, 9, 1, 5, 6 };
            MinMaxArray(arr, out int min, out int max);
            Console.WriteLine($"The minimum value in the array is: {min}");
            Console.WriteLine($"The maximum value in the array is: {max}");
            Console.WriteLine("-------------------");
            Console.WriteLine($"The factorial of the number is: {Factorial(5)}");
            Console.WriteLine("-------------------");
            string str = "Hello World";
            Console.WriteLine(ChangeChar(str, 6, 'K'));
            Console.WriteLine("-------------------");
            int[] arr2 = { 5, 2, 9, 1, 5, 6 };
            Console.WriteLine($"The second largest number in the array is: {SecondLargest(arr2)}");
            Console.WriteLine("-------------------");
            int[,] array1 = new int[2, 2];
            int[,] array2 = new int[2, 2];

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write("Enter value: ");
                    array1[i, j] = int.Parse(Console.ReadLine());
                    array2[i, j] = array1[i, j];
                }
            }

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(array2[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("-------------------");
            int[] array = { 1, 2, 3, 4, 5 };

            for (int i = array.Length - 1; i >= 0; i--)
            {
                Console.Write(array[i] + " ");
            }

            Console.ReadKey();
        }
    }
}
