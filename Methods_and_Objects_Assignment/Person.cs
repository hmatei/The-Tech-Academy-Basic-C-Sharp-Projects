using System;

public class Person
{
    // Stores the person's first and last names.
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";

    // Displays the person's full name in the console.
    public void SayName()
    {
        Console.WriteLine("Name: " + FirstName + " " + LastName);
    }
}