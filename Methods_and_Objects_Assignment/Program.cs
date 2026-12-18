using System;

class Program
{
    static void Main(string[] args)
    {
        // Creates an employee object.
        Employee employee = new Employee();

        // Assigns the employee's first and last names.
        employee.FirstName = "Sample";
        employee.LastName = "Student";

        // Calls the inherited method to display the full name.
        employee.SayName();
    }
}
