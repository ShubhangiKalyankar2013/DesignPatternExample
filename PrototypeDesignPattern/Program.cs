using PrototypeDesignPattern.MemberwiseClone;

namespace PrototypeDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {

        //MemberwiseClone
        Employee employee = new Employee();
        employee.Name = "John Doe";
        employee.Department = "IT";

        Employee clonedEmployee = employee.GetClone();
        clonedEmployee.Name = "Jane Smith";

        Console.WriteLine($"Original Employee: {employee.Name}, Department: {employee.Department}");
        Console.WriteLine($"Cloned Employee: {clonedEmployee.Name}, Department: {clonedEmployee.Department}");

        //shallow copy
        Employee employee1 = new Employee();
        employee1.Name = "John Doe";
        employee1.Department = "IT";
        employee1.EmployeeAddress = new Address { City = "Mumbai" };

        Employee clonedEmployee1 = employee1.GetClone();
        clonedEmployee1.Name = "Jane Smith";
        clonedEmployee.EmployeeAddress.City = "Pune";

        Console.WriteLine($"Original Employee: {employee1.Name}, Department: {employee1.Department}, City: {employee1.EmployeeAddress.City}");
        Console.WriteLine($"Cloned Employee: {clonedEmployee1.Name}, Department: {clonedEmployee1.Department}, City: {clonedEmployee1.EmployeeAddress.City}");

        //deep copy
        Employee employee2 = new Employee();
        employee2.Name = "John Doe";
        employee2.Department = "IT";
        employee2.EmployeeAddress = new Address { City = "Mumbai" };

        Employee clonedEmployee2 = employee2.GetClone();
        clonedEmployee2.Name = "Jane Smith";
        clonedEmployee2.EmployeeAddress.City = "Pune";
        Console.WriteLine($"Original Employee: {employee2.Name}, Department: {employee2.Department}, City: {employee2.EmployeeAddress.City}");
        Console.WriteLine($"Cloned Employee: {clonedEmployee2.Name}, Department: {clonedEmployee2.Department}, City: {clonedEmployee2.EmployeeAddress.City}");
    }


}
