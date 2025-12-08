using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IEmployeeTypeService
{
    Task<Result> GetEmployeeTypesAsync();
    Task<Result> GetEmployeeTypeByIdAsync(Guid id);
    Task<Result> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
    Task<Result> UpdateEmployeeTypeAsync(Guid id, EmployeeTypeDto employeeTypeDto);
    Task<Result> DeleteEmployeeTypeAsync(Guid id);
}
