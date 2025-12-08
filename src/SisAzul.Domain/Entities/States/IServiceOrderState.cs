namespace SisAzul.Domain.Entities.States;

public interface IServiceOrderState
{
    string Name { get; }

    void Schedule(ServiceOrder order, DateTime scheduledDate);
    void Start(ServiceOrder order);
    void Complete(ServiceOrder order);
    void Finalize(ServiceOrder order);
    void Cancel(ServiceOrder order);
}
