public class PhotographyBooking
{
    // Stores the client's name and session hours.
    public string ClientName { get; set; }
    public int Hours { get; set; }

    // Calls the second constructor with a default session of one hour.
    public PhotographyBooking(string clientName) : this(clientName, 1)
    {
    }

   // Initializes the client's name and session hours. 
    public PhotographyBooking(string clientName, int hours)
    {
        ClientName = clientName;
        Hours = hours;
    }
}