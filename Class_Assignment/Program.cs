using System;

class Program
{
    static void Main(string[] args)
    {
        // Displays the welcome message.
        Welcome.Display();

        // Creates an instance of the Pizza class.
        Pizza pizza = new Pizza();

        // Collects the total number of pizza slices.
        Console.WriteLine("Enter the number of pizza slices:");
        int slices = Convert.ToInt32(Console.ReadLine());

        // Displays the slices divided between two people.
        pizza.DivideSlices(slices);

        // Retrieves and displays the result from the overloaded method.
        pizza.DivideSlices(slices, out int result);
        Console.WriteLine("Each person receives " + result + " slices.");
    }
}
