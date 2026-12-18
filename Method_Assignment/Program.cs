using System;

namespace MethodSubmissionAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creates a TicketCalculator object to access its calculation method.
            TicketCalculator calculator = new TicketCalculator();

            // Displays the name of the application.
            Console.WriteLine("Welcome to the Ticket Price Calculator!");

            // Read the ticket price and convert the input to an integer.
            Console.WriteLine("Enter the price of one ticket:");
            int price = Convert.ToInt32(Console.ReadLine());

            // Read the quantity as text so the user can leaved it blank.
            Console.WriteLine("Enter the number of tickets (optional).");
            Console.WriteLine("Press Enter to purchase one ticket:");
            string quantityInput = Console.ReadLine() ?? "";

            // Store the total cost returned by the calculation method.
            int total;

            // Check whether the user left the quantity blank.
            if (string.IsNullOrWhiteSpace(quantityInput))
            {
                // Uses the default quantity when no quantity is entered.
                total = calculator.CalculateTotal(price);
            }
            else
            {
                // Converts the entered quantity to an integer.
                int quantity = Convert.ToInt32(quantityInput);

                // Calculates the total using the price and entered quantity.
                total = calculator.CalculateTotal(price, quantity);
            }

            // Displays the calculated ticket cost.
            Console.WriteLine("Your total ticket cost is: $" + total);

            // Keep the console open until the user presses Enter.
            Console.ReadLine();
        }
    }
}
