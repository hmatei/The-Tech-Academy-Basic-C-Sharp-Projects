using System;

// Employee inherits properties and methods from Person.
public class Employee : Person
{
    // Displays the employee's full name in the console.
    public override void SayName()
    {
        Console.WriteLine("Name: " + firstName + " " + lastName);
    }
}