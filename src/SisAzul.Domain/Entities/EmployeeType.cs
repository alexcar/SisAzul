using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class EmployeeType: Entity, INullObject<EmployeeType>
{
    public string Name { get; init; } = string.Empty;
    public ICollection<Employee> Employees { get; init; } = [];

    public static EmployeeType Empty()
    {
        return new EmployeeType();
    }

    public EmployeeType Update(string name)
    {
        return new EmployeeType
        {
            Name = name,
            Employees = this.Employees
        };
    }
}
