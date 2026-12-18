// Abstract base class that stores a person's information.
public abstract class Person
{
    // Stores the person's first name
    public string firstName { get; set; } = "";

    // Stores the person's last name.
    public string lastName { get; set; } = "";

    // Requires derived classes to implement this method.
    public abstract void SayName();
}