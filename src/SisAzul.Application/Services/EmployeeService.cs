using AutoMapper;
using SisAzul.Application.DTOs;
using SisAzul.Application.Interfaces;
using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Application.Services;

public class EmployeeService(IUnitOfWork unitOfWork, IMapper mapper) : IEmployeeService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<Result> GetEmployeesAsync()
    {
        var employees = await _unitOfWork.Employees.GetAllAsync();

        if (!employees.Any())
        {
            var notFound = new OperationResultMessage("Employee not found", HttpStatusCodes.NotFound);
            
            return new Result(notFound);
        }

        var employeesDto = _mapper.Map<IEnumerable<EmployeeDto>>(employees);

        return Result.WithData(employeesDto);
    }

    public async Task<Result> GetEmployeeByIdAsync(Guid id)
    {
        var employee = await _unitOfWork.Employees.GetByIdAsync(id);

        if (employee == null || employee.Id == Guid.Empty)
        {
            var notFound = new OperationResultMessage("Employee not found", HttpStatusCodes.NotFound);

            return new Result(notFound);
        }

        var employeeDto = _mapper.Map<EmployeeDto>(employee);

        return Result.WithData(employeeDto);
    }

    public async Task<Result> CreateEmployeeAsync(EmployeeDto employeeDto)
    {
        var employee = _mapper.Map<Employee>(employeeDto);

        await _unitOfWork.Employees.AddAsync(employee);
        await _unitOfWork.SaveAsync();

        return Result.WithData(employee);
    }

    public async Task<Result> UpdateEmployeeAsync(Guid id, EmployeeDto employeeDto)
    {
        if (employeeDto.Id == Guid.Empty)
        {
            var error = new OperationResultMessage("Employee ID is required in the body", HttpStatusCodes.BadRequest);
            
            return new Result(error);
        }

        if (id != employeeDto.Id)
        {
            var error = new OperationResultMessage("ID mismatch between route and body", HttpStatusCodes.BadRequest);

            return new Result(error);
        }

        var existingEmployee = await _unitOfWork.Employees.GetByIdAsync(id);

        if (existingEmployee == null)
        {
            var error = new OperationResultMessage("Employee not found", HttpStatusCodes.NotFound);
            
            return new Result(error);
        }

        existingEmployee.Update(employeeDto.Name, employeeDto.Email, employeeDto.Phone,
                _mapper.Map<Address>(employeeDto.Address),
                _mapper.Map<EmployeeType>(employeeDto.EmployeeType));

        await _unitOfWork.Employees.UpdateAsync(existingEmployee);
        await _unitOfWork.SaveAsync();

        var updatedEmployeeDto = _mapper.Map<EmployeeDto>(existingEmployee);

        return Result.WithData(updatedEmployeeDto);        
    }

    public async Task<Result> DeleteEmployeeAsync(Guid id)
    {
        var existingEmployee = await _unitOfWork.Employees.GetByIdAsync(id);

        if (existingEmployee == null) 
        { 
            var error = new OperationResultMessage("Employee not found", HttpStatusCodes.NotFound);
            
            return new Result(error);
        }

        await _unitOfWork.Employees.DeleteAsync(existingEmployee);
        await _unitOfWork.SaveAsync();

        return Result.WithData($"Employee with ID {id} deleted successfully");        
    }   
}
