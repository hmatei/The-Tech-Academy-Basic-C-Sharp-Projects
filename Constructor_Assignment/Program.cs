using System;

class Program
{
    static void Main(string[] args)
    {
        // Sets a fixed hourly rate for photography session.
        const decimal hourlyRate = 150.00m;

        // Creates a booking with a default session length.
        var booking = new PhotographyBooking("Daniella");

        // Calculates the total cost of the photography session.
        decimal total = booking.Hours * hourlyRate;

        // Displays the client's booking details and total cost.
        Console.WriteLine("Welcome to the Photography Booking Sytem!");
        Console.WriteLine("Client: " + booking.ClientName);
        Console.WriteLine("Session Hours: " + booking.Hours);
        Console.WriteLine("Total Cost: $" + total.ToString("F2"));
    }
}
