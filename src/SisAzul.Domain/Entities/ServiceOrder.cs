using SisAzul.Domain.Exceptions;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Domain.Entities;

public class ServiceOrder: Entity, INullObject<ServiceOrder>
{
    public ServiceOrder()
    {
        Status ??= new ServiceOrderStatus { Name = "ServiceOrderStatus", Status = ServiceOrderStateNames.Open };
        CurrentState = new States.OpenState();
        ApplyStateNameToStatus();
    }    
    
    public string Description { get; init; } = string.Empty;
    
    public DateTime? ScheduledAt { get; internal set; }
    public DateTime? StartedAt { get; internal set; }
    public DateTime? CompletedAt { get; internal set; }
    public DateTime? ClosedAt { get; internal set; }
    
    public ServiceOrderStatus Status { get; internal set; } = new ServiceOrderStatus();
    
    public States.IServiceOrderState CurrentState { get; private set; }
    
    public void Schedule(DateTime scheduledDate)
    {
        CurrentState.Schedule(this, scheduledDate);
        ApplyStateNameToStatus();
    }

    public void Start()
    {
        CurrentState.Start(this);
        ApplyStateNameToStatus();
    }

    public void Complete()
    {
        CurrentState.Complete(this);
        ApplyStateNameToStatus();
    }

    public void FinalizeOrder()
    {
        CurrentState.Finalize(this);
        ApplyStateNameToStatus();
    }

    public void Cancel()
    {
        CurrentState.Cancel(this);
        ApplyStateNameToStatus();
    }
    
    internal void SetState(States.IServiceOrderState newState)
    {
        CurrentState = newState ?? throw new DomainException("O estado não pode ser nulo");
        Status ??= new ServiceOrderStatus();
        Status.Status = newState.Name;
    }
    
    public void InitializeStateFromPersisted()
    {
        var stateName = Status?.Status ?? ServiceOrderStateNames.Open;
        CurrentState = stateName switch
        {
            ServiceOrderStateNames.Open => new States.OpenState(),
            ServiceOrderStateNames.Scheduled => new States.ScheduledState(),
            ServiceOrderStateNames.InProgress => new States.InProgressState(),
            ServiceOrderStateNames.Completed => new States.CompletedState(),
            ServiceOrderStateNames.Closed => new States.ClosedState(),
            ServiceOrderStateNames.Cancelled => new States.CancelledState(),
            _ => throw new DomainException($"Estado da ordem de serviço desconhecido '{stateName}'")
        };
    }

    private void ApplyStateNameToStatus()
    {
        Status ??= new ServiceOrderStatus();
        Status.Status = CurrentState?.Name ?? ServiceOrderStateNames.Open;
    }

    public static ServiceOrder Empty()
    {
        return new ServiceOrder();
    }
}
