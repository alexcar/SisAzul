namespace SisAzul.Domain.Entities;

public abstract class Person : Entity
{
    public string Name { get; protected set; } = string.Empty;
    public string Email { get; protected set; } = string.Empty;
    public string Phone { get; protected set; } = string.Empty;
    public Address Address { get; protected set; } = default!;
}
