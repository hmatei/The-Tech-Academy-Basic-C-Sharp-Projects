using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Creates a list of ten employees with their IDs and names.
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, FirstName = "Joe", LastName = "Smith" },
            new Employee { Id = 2, FirstName = "Olivia", LastName = "Wilson"},
            new Employee { Id = 3, FirstName = "Emma", LastName = "Brown"},
            new Employee { Id = 4, FirstName = "Liam", LastName = "Clark"},
            new Employee { Id = 5, FirstName = "Sophia", LastName="Taylor"},
            new Employee { Id = 6, FirstName = "Joe", LastName = "Martin"},
            new Employee { Id = 7, FirstName = "Noah", LastName = "Andersen"},
            new Employee { Id = 8, FirstName = "Isabella", LastName = "Lee"},
            new Employee { Id = 9, FirstName = "Lucas", LastName = " Harris"},
            new Employee { Id = 10, FirstName = "Mia", LastName = "White"}
        };

        // Creates an empty list to store employees named Joe.
        List<Employee> joeEmployees = new List<Employee>();

        // Checks each employee's first name and adds matching employees to the list.
        foreach (Employee employee in employees)
        {
            if (employee.FirstName == "Joe")
            {
                joeEmployees.Add(employee);
            }
        }

        // Uses a lambda expression to create a list of employees named Joe.
        List<Employee> joeLambda = employees.Where(e => e.FirstName == "Joe").ToList();

        // Uses a lambda expression to select employees with an ID greater than 5.
        List<Employee> idGreaterThanFive = employees.Where(e => e.Id > 5).ToList();

        // Displays employees found using the foreach loop.
        Console.WriteLine("Employees named Joe (foreach):");
        foreach (Employee employee in joeEmployees)
        {
            Console.WriteLine(employee.FirstName + " " + employee.LastName);
        }

        // Displays employees found using the lambda expression.
        Console.WriteLine("\nEmployees name Joe (lambda):");
        foreach (Employee employee in joeLambda)
        {
            Console.WriteLine(employee.FirstName + " " + employee.LastName);
        }

        // Displays employees whose IDs are greater than 5.
        Console.WriteLine("\nEmployees with an ID greater than 5:");
        foreach(Employee employee in idGreaterThanFive)
        {
            Console.WriteLine(employee.Id + " - " + employee.FirstName + " " + employee.LastName);
        }
    }
}
