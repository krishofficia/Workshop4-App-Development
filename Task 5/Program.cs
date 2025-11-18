using System;

namespace task1
{
    class Program
    {
        static void Main(string[] args)
        {
            // ---------- Task 1: Sum from 1 to N using for loop ----------
            Console.Write("Enter a number (N): ");
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine("Sum from 1 to " + N + " is: " + sum);


            // ---------- Task 2: Print numbers from 1 to 20 using while loop ----------
            Console.WriteLine("\nNumbers from 1 to 20 (skip multiples of 4, stop at 15):");

            int num = 1;
            while (num <= 20)
            {
                if (num == 15)
                    break;

                if (num % 4 == 0)
                {
                    num++;
                    continue;
                }

                Console.WriteLine(num);
                num++;
            }


            // ---------- Task 3: Sum of array elements using foreach loop ----------
            Console.WriteLine("\nSum of array elements:");

            int[] numbers = { 2, 4, 6, 8, 10 };
            int total = 0;

            foreach (int x in numbers)
            {
                total += x;
            }

            Console.WriteLine("Array sum = " + total);

            Console.ReadLine();
        }
    }
}