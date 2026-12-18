using System;

class Program
{
    static void Main(string[] args)
    {
        // Creates the first employee and assigns their information.
        Employee employee1 = new Employee();
        employee1.Id = 101;
        employee1.FirstName = "Madison";
        employee1.LastName = "Bennett";

        // Creates the second employee and assigns their information
        Employee employee2 = new Employee();
        employee2.Id = 102;
        employee2.FirstName = "Olivia";
        employee2.LastName = "Johnson";

        // Displays whether the employee IDs are equal.
        Console.WriteLine("Employees are equal: " +
            (employee1 == employee2));

        // Displays whether the employee IDs are different.
        Console.WriteLine("Employees are not equal: " +
            (employee1 != employee2));
    }
}
