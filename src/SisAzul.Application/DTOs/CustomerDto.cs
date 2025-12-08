namespace SisAzul.Application.DTOs;

public record CustomerDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required AddressDto Address { get; set; }
        
}
