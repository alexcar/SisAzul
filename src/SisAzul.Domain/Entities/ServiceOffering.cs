using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class ServiceOffering: Entity, INullObject<ServiceOffering>
{
    public string Name { get; init; } = string.Empty;
    public ICollection<ServiceLineItem> ServiceLineItems { get; init; } = [];

    public static ServiceOffering Empty()
    {
        return new ServiceOffering();
    }

    public ServiceOffering Update(string name)
    {
        return new ServiceOffering
        {
            Name = name,
            ServiceLineItems = this.ServiceLineItems
        };
    }
}
