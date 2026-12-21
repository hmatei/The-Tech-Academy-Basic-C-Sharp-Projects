using System;
using System.Net.Http.Headers;

class Program
{
    // Defines the seven days of the week as named constants.
    public enum DaysOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    static void Main(string[] args)
    {
        // Prompts the user to enter the current day.
          Console.WriteLine("Please enter the current day of the week:");

        // Stores the user's input as a string.
        string userInput = Console.ReadLine() ?? "";

        try
        {
            // Converts the input into a DaysOfWeek enum value.
            // True allows uppercase and lowercase input.
            DaysOfWeek currentDay = (DaysOfWeek)Enum.Parse(
                typeof(DaysOfWeek), userInput, true);

            // Ensures the input matches an actual day name.
            if (!Enum.IsDefined(typeof(DaysOfWeek), currentDay)
                || !string.Equals(userInput.Trim(), currentDay.ToString(),
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException();
            }

            // Displays the successfully entered day.
            Console.WriteLine("Today is " + currentDay + ".");    
        }
        catch (Exception)
        {
            // Displays an error message when the input is invalid.
            Console.WriteLine("Please enter an actual day of the week.");
        }  
    }    
}
