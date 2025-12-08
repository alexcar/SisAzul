using SisAzul.Domain.Exceptions;

namespace SisAzul.Domain.Entities.States;

public abstract class ServiceOrderStateBase : IServiceOrderState
{
    public abstract string Name { get; }

    public virtual void Schedule(ServiceOrder order, DateTime scheduledDate) =>
        ThrowInvalidTransition(nameof(Schedule));

    public virtual void Start(ServiceOrder order) =>
        ThrowInvalidTransition(nameof(Start));

    public virtual void Complete(ServiceOrder order) =>
        ThrowInvalidTransition(nameof(Complete));

    public virtual void Finalize(ServiceOrder order) =>
        ThrowInvalidTransition(nameof(Finalize));

    public virtual void Cancel(ServiceOrder order) =>
        ThrowInvalidTransition(nameof(Cancel));

    protected static void ThrowInvalidTransition(string operation) =>
        throw new DomainException($"A operação '{operation}' não é permitida no estado atual da ordem de serviço.");
}
