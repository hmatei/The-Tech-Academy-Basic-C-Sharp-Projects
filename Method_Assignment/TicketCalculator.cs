namespace MethodSubmissionAssignment
{
    // Handles calculations for ticket purchases.
    public class TicketCalculator
    {
        // Calculates the total ticket cost.
        // The quantity defaults to one when it is not provided.
        public int CalculateTotal(int price, int quantity = 1)
        {
            // Multiply the ticket price by the quantity and return the total.
            return price * quantity;
        }
    }
}