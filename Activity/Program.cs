using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int SIZE = 5;

            int[] ages = new int[SIZE];

            int teenagerCount = 0;



            for (int i = 0; i < SIZE; i++)

            {

                int age;

                while (true)

                {

                    Console.Write($"Enter age for customer {i + 1} (10-99): ");

                    string input = Console.ReadLine();

                    if (int.TryParse(input, out age) && age >= 10 && age <= 99)

                    {

                        ages[i] = age;

                        if (age >= 13 && age <= 19)

                            teenagerCount++;

                        break;

                    }

                    else

                    {

                        Console.WriteLine("Invalid age. Please enter a value between 10 and 99.");

                    }

                }

            }



            // Output the valid ages

            Console.WriteLine("\nList of valid ages: " + string.Join(", ", ages));

            Console.WriteLine($"Number of teenagers (13-19): {teenagerCount}");

        }
    }
}

