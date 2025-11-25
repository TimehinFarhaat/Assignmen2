using Assignment2;
using System;
using System.Collections.Generic;
using System.Linq;




public class Program
{
    public static void Main()
    {
        // 1. Create the dataset (List of Employees)
        List<Employee> employees = new List<Employee>
        {
            new Employee { Id = 1, FirstName = "Alice", LastName = "Smith", Age = 30, Department = "Engineering", Salary = 75000M },
            new Employee { Id = 2, FirstName = "Bob", LastName = "Johnson", Age = 45, Department = "Sales", Salary = 92000M },
            new Employee { Id = 3, FirstName = "Charlie", LastName = "Williams", Age = 35, Department = "Engineering", Salary = 80000M },
            new Employee { Id = 4, FirstName = "David", LastName = "Brown", Age = 28, Department = "Sales", Salary = 65000M },
            new Employee { Id = 5, FirstName = "Eve", LastName = "Jones", Age = 50, Department = "HR", Salary = 110000M },
            new Employee { Id = 6, FirstName = "Frank", LastName = "Miller", Age = 42, Department = "Engineering", Salary = 90000M }
        };

        Console.WriteLine("--- All Employees ---");
        DisplayEmployees(employees);

        Console.WriteLine("\n\n---Employees ---\n");
        SortbyDepartmentandLastName(employees,"Sales");
        Console.WriteLine("\n\n---Employees ---\n");
        SortByDepartmentAndDisplayNameAndSalary(employees, "Engineering");
        Console.WriteLine("\n\n---Employees ---\n");
        CountEmployeesInEAchDepartment(employees);
        Console.WriteLine("\n\n---Employees ---\n");
        OlderThanAgeAndDescending(employees, 30);
        Console.WriteLine("\n\n---Employees ---\n");
        getAverageSalary(employees);






    }

 
    public static void DisplayEmployees(IEnumerable<Employee> employees)
    {
        foreach (var emp in employees)
        {
            Console.WriteLine($"ID: {emp.Id}, Name: {emp.FirstName} {emp.LastName}, Age: {emp.Age}, Dept: {emp.Department}, Salary: {emp.Salary:C}");
        }
    }

    public static void SortbyDepartmentandLastName(IEnumerable<Employee> employees, string department)
    {
        var engineeringEmployees = employees
            .Where(e => e.Department == department)
            .OrderBy(e => e.LastName);

        Console.WriteLine($"\n--- {department} Department Employees");
        DisplayEmployees(engineeringEmployees);
    }

    public static void SortByDepartmentAndDisplayNameAndSalary(IEnumerable<Employee> employees, string department)
    {
        var salesSalaries = employees
            .Where(e => e.Department == department)
            .Select(e => new { FullName = $"{e.FirstName} {e.LastName}", e.Salary });

        Console.WriteLine("\n Sales Employees Full Name and Salary ");
        foreach (var employee in salesSalaries)
        {
            Console.WriteLine($"Name: {employee.FullName}, Salary: {employee.Salary:C}");
        }
    }



    public static void CountEmployeesInEAchDepartment(IEnumerable<Employee> employees)
    {
        var departmentGroups = employees.GroupBy(e => e.Department);

        Console.WriteLine("\n--- Employee Count by Department ---");
        foreach (var group in departmentGroups)
        {
            Console.WriteLine($"Department: {group.Key}, Count: {group.Count()}");
        }

    }

    public static void OlderThanAgeAndDescending(IEnumerable<Employee> employees,int age)
    {
        var olderEmployees = from e in employees
                             where e.Age > age
                             orderby e.Age descending
                             select e;

        Console.WriteLine($"\n--- Employees Older Than {age}");
        DisplayEmployees(olderEmployees);
    }

    public static void getAverageSalary(IEnumerable<Employee> employees)
    {
        var averageSalary = employees.Average(e => e.Salary);
        Console.WriteLine($"Average Salary: {averageSalary:C}");
    }
}
