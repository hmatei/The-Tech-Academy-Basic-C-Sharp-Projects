using System;

public class Pizza
{
    // Calculates and displays the number of slices per person.
    public void DivideSlices( int slices)
    {
        Console.WriteLine("Slices per person: " + slices / 2);
    }

    // Stores the number of slices per person in an output parameter.
    public void DivideSlices(int slices, out int result)
    {
        result = slices / 2;
    }
}