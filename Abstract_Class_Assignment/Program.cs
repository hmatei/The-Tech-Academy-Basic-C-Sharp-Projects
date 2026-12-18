using System;

class Program
{
    // Entry point of the console application.
    static void Main(string[] args)
    {
        // Creates an employee object.
        Employee employee = new Employee();

        // Assigns the employee's first and last name.
        employee.firstName = "Sample";
        employee.lastName = "Student";

        // Calls the method to display the employee's name.
        employee.SayName();
    }
}
