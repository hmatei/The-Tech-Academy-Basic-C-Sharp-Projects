// Assignment Part 1

Console.WriteLine("Welcome to the Royal Pearl Hotel and Resort!");
Console.WriteLine("Hotel Reservation System");

// Creates a one-dimensional array of hotel room types.
string[] rooms = { "Standard", "Deluxe", "Suite", "Penthouse"};

// Asks the user to enter a room status
Console.WriteLine("\nEnter a status to add to each room:");
string status = Console.ReadLine() ?? "";

// Append the user's text to each room type.
for (int i = 0; i < rooms.Length; i++)
{
    rooms[i] = rooms[i] + " - " + status;
}

// Loops through the array and display each updated room
foreach (string room in rooms)
{
    Console.WriteLine(room);
}



// Assignment Part 2

Console.WriteLine("\nPreparing rooms for guests:");

// Set the starting room number
int roomNumber = 1;

// Originally, this loop was infinite because the room number never increased.
while (roomNumber <= 3)
{
    Console.WriteLine("Preparing room #" + roomNumber);

    // Fixed the infinite loop by increasing the
    // room number until the condition becomes false
    roomNumber++;
}



// Assignment Part 3

Console.WriteLine("\nCounting available hotel rooms:");

// Use the less than operator to count standard rooms
for (int i = 1; i < 5; i++)
{
    Console.WriteLine("Standard room #" + i);
}

// Use the less than or equal to operator to count deluxe rooms
for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Deluxe room #" + i);
}



// Assignment Part 4

// Creates a list of unique hotel room types.
List<string> roomTypes = new List<string>()
{
    "Standard", "Deluxe", "Suite", "Penthouse", "Family"
};

// Asks the user to search for a room type
Console.WriteLine("\nEnter a room type to search for:");
string roomSearch = Console.ReadLine() ?? "";

// Track whether a matching room type is found.
bool roomFound = false;

// Loop through the list to find a matching room type.
for (int i = 0; i < roomTypes.Count; i++)
{
    if (roomTypes[i] == roomSearch)
    {
        // Displays the index of the matching room type
        Console.WriteLine("Room type found at index: " + i);
        roomFound = true;

        // Stops the loop once a match is found
        break;
    }
}

// Notify the user if the room type is not on the list
if (!roomFound)
{
    Console.WriteLine("Your input is not on the list.");
}



// Assignment Part 5

// Creates a list of hotel reservations containing duplicates
List<string> reservations = new List<string>()
{
    "Suite", "Standard", "Deluxe", "Suite", "Family"
};

// Asks the user to search for a reserved room type.
Console.WriteLine("\nEnter a room type to search for in reservations:");
string reservationSearch = Console.ReadLine() ?? "";

// Tracks whether a matching reservation is found
bool reservationFound = false;

// Loop through all hotel reservations
for (int i = 0; i < reservations.Count; i++)
{
    if (reservations[i] == reservationSearch)
    {
        // Display the index of each matching reservation
        Console.WriteLine("Reservation found at index: " + i);
        reservationFound = true;

        //Continue the loop to find all matching reservations
    }
}

// Notify the user if no matching reservation is found
if (!reservationFound)
{
    Console.WriteLine("Your input is not on the list.");
}




// Assignment Part 6

Console.WriteLine("\nReviewing reserved room types:");

// Creates a list containing duplicate room types
List<string> reservationRecords = new List<string>()
{
    "Suite", "Standard", "Deluxe", "Suite", "Family"
};

// Creates an empty list to track room types already encountered
List<string> checkedRooms = new List<string>();

// Loop through each room type in the reservation records
foreach (string room in reservationRecords)
{
    // Check whether the room type has already appeared
    if (checkedRooms.Contains(room))
    {
        Console.WriteLine(room + " - this item is a duplicate");
    }
    else
    {
        // Displays a messsage if the room type has not appeared before
        Console.WriteLine(room + " - this item is unique");

        // Add the room type to the list of checked rooms
        checkedRooms.Add(room);
    }
}

// Displays a closing message
Console.WriteLine("\nHotel reservation review complete!");
Console.WriteLine("Thank you for choosing the Royal Pearl Hotel and Resort!");