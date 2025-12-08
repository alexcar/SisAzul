namespace SisAzul.Application.DTOs;

public record ServiceOrderDto
{
    public Guid Id { get; set; } = Guid.Empty;
    public required DateTime OpeningDate { get; set; }
    public DateTime? ClosingDate { get; set; } 
    public required string Description { get; set; }
    public required string CustomerName { get; set; }
    public required DateTime OrderDate { get; set; }
    public required List<ServiceLineItemDto> LineItems { get; set; }
}
