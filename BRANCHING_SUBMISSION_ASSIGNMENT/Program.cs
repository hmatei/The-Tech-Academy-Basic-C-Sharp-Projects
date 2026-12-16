using System;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Displays the Welcome Message.
        Console.WriteLine("Welcome to Package Express. Please follow the instructions bellow.");

        // Asks the user for the package weight.
        Console.WriteLine("Please enter the package weight:");
        decimal weight = Convert.ToDecimal(Console.ReadLine());

        // Checks if the package is too heavy.
        if (weight > 50)
        {
            Console.WriteLine("Package is too heavy to be shipped via Package Express. Have a good day!");
            return;
        }

        // Asks the user for the package width.
        Console.WriteLine("Please enter the package width:");
        decimal width = Convert.ToDecimal(Console.ReadLine());

        // Asks the user for the package height.
        Console.WriteLine("Please enter the package height:");
        decimal height = Convert.ToDecimal(Console.ReadLine());

        // Asks te user for the package length.
        Console.WriteLine("Please enter the package length:");
        decimal length = Convert.ToDecimal(Console.ReadLine());

        // Checks if the total dimensions exceed 50.
        if (width + height + length > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Calculates the estimated shipping cost.
        decimal quote = (width * height * length * weight) / 100;

        // Displays the shipping quote as a dollar amount.
        Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("F2"));

        // Thanks the user.
        Console.WriteLine("Thank you!");
    }
}
