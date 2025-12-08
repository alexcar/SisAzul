using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IEmployeeService
{
    Task<Result> GetEmployeesAsync();
    Task<Result> GetEmployeeByIdAsync(Guid id);
    Task<Result> CreateEmployeeAsync(EmployeeDto employeeDto);
    Task<Result> UpdateEmployeeAsync(Guid id, EmployeeDto employeeDto);
    Task<Result> DeleteEmployeeAsync(Guid id);    
}
