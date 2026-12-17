using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Creates a list of integers.
        List<int> numbers = new List<int>() { 20, 40, 60, 80, 100 };

        // Ask the user to enter a number.
        Console.WriteLine("Enter a number to divide each number in the list by:");

        // Attempt to execute the code inside the try block.
        try
        {
            // Convert the user's input into an integer.
            int divisor = Convert.ToInt32(Console.ReadLine());

            // Loop through each integer in the list.
            foreach (int number in numbers)
            {
                // Divide each integer and display the result.
                Console.WriteLine(number / divisor);
            }
        }
        catch (Exception ex)
        {
            // Catch and display any error messages.
            Console.WriteLine(ex.Message);
        }

        // Confirm the program continued after the try/catch block.
        Console.WriteLine("The program has exited the try/catch block and continued execution.");
    }
}
