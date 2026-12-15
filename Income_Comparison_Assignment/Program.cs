using System;

class Program
{
    static void Main(string[] args)
    {
        // Display the title of the program.
        Console.WriteLine("Anonymous Income Comparison Program");


        // Get the hourly rate and weekly hours for Person 1.
        Console.WriteLine("Person 1");
        Console.WriteLine("Hourly Rate?");
        decimal hourlyRate1 = Convert.ToDecimal(Console.ReadLine());

        Console.WriteLine("Hours worked per week?");
        decimal hoursWorked1 = Convert.ToDecimal(Console.ReadLine());


        // Get the hourly rate and weekly hours for Person 2.
        Console.WriteLine("Person 2");
        Console.WriteLine("Hourly Rate?");
        decimal hourlyRate2 = Convert.ToDecimal(Console.ReadLine());

        Console.WriteLine("Hours worked per week?");
        decimal hoursWorked2 = Convert.ToDecimal(Console.ReadLine());

        // Calculate and displays the annual salary for Person 1.
        decimal annualSalary1 = hourlyRate1 * hoursWorked1 * 52;
        Console.WriteLine("Annual salary of Person 1:");
        Console.WriteLine(annualSalary1.ToString("#,0.##"));

        // Calculate and displays the annual salary for Person 2.
        decimal annualSalary2 = hourlyRate2 * hoursWorked2 * 52;
        Console.WriteLine("Annual salary of Person 2:");
        Console.WriteLine(annualSalary2.ToString("#,0.##"));

        // Compare the annual salaries of Person 1 and Person 2 and displays true or false.
        Console.WriteLine("Does Person 1 make more money than Person 2?");
        bool comparison = annualSalary1 > annualSalary2;
        Console.WriteLine(comparison);

        // Keeps the console window open.
        Console.ReadLine();
    }
}
