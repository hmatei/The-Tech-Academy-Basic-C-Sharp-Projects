public class Employee
{
    // Stores the employee's identification number.
    public int Id { get; set; }

    // Stores the employee's first name.
    public string FirstName { get; set; } = "";

    // Stores the employee's last name.
    public string LastName { get; set; } = "";

    // Checks whether two employees have the same ID.
    public static bool operator ==(Employee emp1, Employee emp2)
    {
        return emp1.Id == emp2.Id;
    }

    // Checks whether two employee have different IDs.
    public static bool operator !=(Employee emp1, Employee emp2)
    {
        return emp1.Id != emp2.Id;
    }

    // Determines equality based on the employee's ID.
    public override bool Equals (object? obj)
    {
        return obj is Employee emp && Id == emp.Id;
    }

    // Generates a hash code based on the employee's ID.
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}