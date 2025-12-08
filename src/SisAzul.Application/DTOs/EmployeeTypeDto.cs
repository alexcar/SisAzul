namespace SisAzul.Application.DTOs;

public record EmployeeTypeDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public required string TypeName { get; set; }
}
