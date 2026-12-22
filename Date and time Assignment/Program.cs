using System;

class Program
{
    static void Main(string[] args)
    {
        // Stores the current date and time.
        DateTime now = DateTime.Now;

        // Displays the current date and time to the user.
        Console.WriteLine("Today's date and time: " + now);

        // Ask the user how many hours to add.
        Console.WriteLine("How many hours would you like to add?");

        // Reads and converts the user's input into a number.
        int number = Convert.ToInt32(Console.ReadLine());

        // Calculates the future date and time by adding hours.
        DateTime result = now.AddHours(number);

        // Displays the calculated date and time.
        Console.WriteLine("The future date and time will be: " + result);
    }
}
