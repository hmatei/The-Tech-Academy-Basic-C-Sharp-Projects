using System;

namespace MethodClassSubmissionAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creates a Bakery object to process cupcake orders.
            Bakery bakery = new Bakery();

            // Process an order containing three boxes of cupcakes.
            bakery.ProcessOrder(3, 101);

            // Separates the orders for easier reading.
            Console.WriteLine();

            // Process another order using named parameters.
            bakery.ProcessOrder(boxes: 5, orderNumber: 102);
        }
    }
}
