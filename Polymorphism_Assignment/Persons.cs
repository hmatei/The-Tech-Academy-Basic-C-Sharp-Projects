// Defines a base class for storing a person's information.
public abstract class Person
{
    // Stores the person's first and last name.
    public string FirstName { get; set; } = "";
    public string LastName{ get; set; } = "";

    // Requires derived classes to implement the SayName method.
    public abstract void SayName();
}