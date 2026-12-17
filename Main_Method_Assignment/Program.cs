using System;

// Contains the main entry point of the application.
class Program
{
    static void Main(string[] args)
    {
        // Creates an object to perform the addition calculation.
        MathOperations math1 = new MathOperations();

        // Adds 10 to 20 and displays the calculated result.
        int result1 = math1.Calculate(20);
        Console.WriteLine("Addition result: " + result1);

        // Creates an object to perform the multiplication calculation.
        MathOperations math2 = new MathOperations();

        // Doubles 12.5 and displays the reult as an integer.
        // The m suffix identifies the value as a decimal.
        int result2 = math2.Calculate(12.5m);
        Console.WriteLine("Multiplication result: " + result2);

        // Creates an object to perform the subtraction calculation.
        MathOperations math3 = new MathOperations();

        // Converts the string "50" to an integer and subtracts 5.
        int result3 = math3.Calculate("50");

        // Displays the final subtraction result in the console.
        Console.WriteLine("Subtraction result: " + result3);
    }
}
