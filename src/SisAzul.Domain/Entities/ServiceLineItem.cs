using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class ServiceLineItem: Entity, INullObject<ServiceLineItem>
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    
    public ServiceOffering ServiceOffering { get; init; } = new();
    public Guid ServiceOfferingId { get; init; }
    public Product Product { get; init; } = new();
    public Guid ProductId { get; init; }

    public static ServiceLineItem Empty()
    {
        return new ServiceLineItem();
    }
}
