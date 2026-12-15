using System;

class Program
{
    static void Main()
    {
        // Ask the applicant for their age.
        Console.WriteLine("What is your age?");
        int age = Convert.ToInt32(Console.ReadLine());
        
        // Ask the applicant if they have ever had a DUI.
        Console.WriteLine("Have you ever had a DUI?");
        bool dui = Convert.ToBoolean(Console.ReadLine());

        // Asks how many speeding tickets applicant has.
        Console.WriteLine("How many speeding tickets do you have?");
        int tickets = Convert.ToInt32(Console.ReadLine());

        // Determines if the applicant qualifies for car insurance.
        bool qualified = age > 15 && !dui && tickets <= 3;

        // Display the qualification results.
        Console.WriteLine("Qualified?");
        Console.WriteLine(qualified.ToString() .ToLower());
    }
}
