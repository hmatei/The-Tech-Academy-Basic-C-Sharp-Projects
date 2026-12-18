// Creates an Employee object using the IQuittable interface type.
IQuittable employee = new Employee()
{
    FirstName = "Jamie",
    LastName = "Wilsons"
};

// Calls the employee's Quit method through the interface.
employee.Quit();
