using SisAzul.Domain.Interfaces;
using System.Linq.Expressions;

namespace SisAzul.Domain.Entities;

public class Employee: Person, INullObject<Employee>
{
    public EmployeeType EmployeeType { get; protected set; } = default!;

    public Employee(string name, string email, string phone, Address address, EmployeeType employeeType)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
        EmployeeType = employeeType;
    }

    public Employee()
    {
    }

    public void Create(Guid id, DateTime createdAt)
    {
        SetId(id);
        SetCreatedAt(createdAt);
        Activate();
    }

    public void Update(string name, string email, string phone, Address address, EmployeeType employeeType)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
        EmployeeType = employeeType;

        if (!IsActive)
        {
            Activate();
        }
        else
        {
            Deactivate();
        }
    }

    public static Expression<Func<Employee, bool>> IsActiveSpecification() => x => x.IsActive == true;
    public static Employee Empty()
    {
        return new Employee();
    }
}
