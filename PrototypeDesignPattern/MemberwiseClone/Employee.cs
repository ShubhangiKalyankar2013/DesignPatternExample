using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeDesignPattern.MemberwiseClone;
public class Employee
{
    public string Name { get; set; }
    public string Department { get; set; }
    public Address EmployeeAddress { get; set; } = new Address();
    public Employee GetClone()
    {
        Employee employee = (Employee)this.MemberwiseClone();
        employee.EmployeeAddress = this.EmployeeAddress.GetClone();
        return employee;
    }
}

public class Address
{
    public string City { get; set; }
    public Address GetClone()
    {
        return (Address)this.MemberwiseClone();
    }

}
