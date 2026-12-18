using System;

namespace MethodClassSubmissionAssignment
{
    // Handles cupcake order calculations.
    public class Bakery
    {
        // Processes cupcake boxes and their associated order number.
        public void ProcessOrder(int boxes, int orderNumber)
        {
            // Calculates the total cupcakes with six cupcakes per box.
            int totalCupcakes = boxes * 6;

            // Display the order number and total cupcake quantity.
            Console.WriteLine("Order number: " + orderNumber);
            Console.WriteLine("Total cupcakes: " + totalCupcakes);
        }
    }
}