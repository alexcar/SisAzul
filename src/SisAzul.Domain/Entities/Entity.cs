namespace SisAzul.Domain.Entities;

public abstract class Entity
{
    public Guid Id { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void SetId(Guid id)
    {
        Id = id;
    }

    public Guid GetGuid()
    {
        return Id;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void SetCreatedAt(DateTime createdAt)
    {
        CreatedAt = createdAt;

    }
}
