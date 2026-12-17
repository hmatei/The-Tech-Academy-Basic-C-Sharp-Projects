using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Creates an array of flower types.
        string[] flower = { "Peony", "Carnation", "Rose",  "Tulip"};

        // Asks the user to select a flower index.
        Console.WriteLine("Select a flower index from 0 to 3:");
        int flowerIndex = Convert.ToInt32(Console.ReadLine());

        // Display the selected flower or an error message.
        if (flowerIndex >= 0 && flowerIndex < flower.Length)
        {
            Console.WriteLine(flower[flowerIndex]);
        }
        else
        {
            Console.WriteLine("This index does not exist.");
        }

        // Creates an array of bouquet quantities.
        int[] quantities = { 6, 12, 24, 36};

        // Asks the user to select a quantity index.
        Console.WriteLine("Select a quantity index from 0 to 3:");
        int quantityIndex = Convert.ToInt32(Console.ReadLine());

        // Displays the selected quantity or an error message.
        if (quantityIndex >= 0 && quantityIndex < quantities.Length)
        {
            Console.WriteLine(quantities[quantityIndex]);
        }
        else
        {
            Console.WriteLine("This index does not exist.");
        }

        // Creates a list of ribbon colors.
        List<string> ribbons = new List<string>()
        {
            "Sage Green", "Blush Pink", "Ivory", "Baby Blue"
        };

        // Asks the user to select a ribbon index.
        Console.WriteLine("Select a ribbon index from 0 to 3:");
        int ribbonIndex = Convert.ToInt32(Console.ReadLine());

        // Displays the selected ribbon or an error message.
        if (ribbonIndex >= 0 && ribbonIndex < ribbons.Count)
        {
            Console.WriteLine(ribbons[ribbonIndex]);
        }
        else
        {
            Console.WriteLine("This index does not exist.");
        }
    }
}
