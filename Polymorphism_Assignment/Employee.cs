using System;

// Inherits from Person and implements the IQuittable interface.
public class Employee : Person, IQuittable
{
    // Displays the employee's full name.
    public override void SayName()
    {
        Console.WriteLine("Name: " + FirstName + " " + LastName);
    }

    // Displays a message when the employee resigns.
    public void Quit()
    {
        Console.WriteLine(FirstName + " " + LastName +
            " has resigned from the company.");
    }
}