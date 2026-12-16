using System;

class Program
{
    static void Main()
    {
        // Set the elevator to the first floor.
        int floor = 1;

        // Use a while loop to move up to the fifth floor.
        while (floor < 5)
        {
            floor++;
            Console.WriteLine("Going up to floor " + floor);
        }

        // Displays a message when reaching the top floor.
        Console.WriteLine("Top Floor Reached!");

        // Use a do while loop to return to the first floor.
        do
        {
            floor--;
            Console.WriteLine("Going down to floor " + floor);

        } while (floor > 1);

        // Displays a message when reaching the first floor.
        Console.WriteLine("First Floor Reached!");
    }
}
