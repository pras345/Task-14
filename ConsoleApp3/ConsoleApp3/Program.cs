using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Problem
{
    public class Example2
    {
       public static void Main()
        {
            Console.WriteLine("Enter Number");
            int number = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} x {i} = {number * i}");
            }
            for (int i = 100; i >= 1; i -= 3)
            {
                Console.WriteLine($"Gap of three: {i}");
            }
            int a = 10, b = 20, c = 30;
            Console.WriteLine($" In a Sequence a = {a}, b = {b}, c = {c}");
            Console.WriteLine($" a is {a}");
            Console.WriteLine($" b is {b}");
            Console.WriteLine($" c is {c}");
        }
    }
}