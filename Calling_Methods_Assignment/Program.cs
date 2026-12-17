using System;

class Program
{
    static void Main(string[] args)
    {
        // Displays a welcome message.
        Console.WriteLine("Welcome to the Flower Garden Calculator!");

        // Asks the user to enter a number of flowers.
        Console.WriteLine("How many flowers are in your garden?");
        int number = Convert.ToInt32(Console.ReadLine());

        //Create an instance of the GardenMath class.
        GardenMath garden = new GardenMath();

        // Calls the first method and displays the result.
        Console.WriteLine("After adding 5 flowers: " + garden.AddFlowers(number));

        // Calls the second method and displays the results.
        Console.WriteLine("After doubling your flowers: " + garden.DoubleFlowers(number));

        // Calls the third method and displays the results.
        Console.WriteLine("After removing 2 flowers: " + garden.RemoveFlowers(number));
    }
}
